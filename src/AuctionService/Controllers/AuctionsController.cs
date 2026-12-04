/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using AuctionService.Data;
using AuctionService.Dtos;
using AuctionService.Entities;
using Contracts;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Wolverine.EntityFrameworkCore;

namespace AuctionService;

[ApiController]
[Route("api/auctions")]
public class AuctionsController : ControllerBase
{
    private readonly AuctionDbContext _context;
    private readonly IMapper _mapper;
    private readonly IDbContextOutbox<AuctionDbContext> _outbox;

    public AuctionsController(IMapper mapper, IDbContextOutbox<AuctionDbContext> outbox)
    {
        _context = outbox.DbContext;
        _mapper = mapper;
        _outbox = outbox;
    }

    private async Task<bool> SaveAndFlushAsync()
    {
        var before = _context.ChangeTracker.HasChanges();
        await _outbox.SaveChangesAndFlushMessagesAsync();
        return before;
    }

    [HttpGet]
    public async Task<ActionResult<List<AuctionDto>>> GetAllAuctions(DateTime? date)
    {
        // An auction without an item is broken data that cannot be projected; leave it out so the rest still load.
        var query = _context.Auctions.Where(a => a.Item != null).OrderBy(a => a.Item.Make).AsQueryable();
        if (date.HasValue)
        {
            var since = date.Value.AsUtc();
            query = query.Where(x => x.UpdatedAt > since);
        }

        return await query.ProjectToType<AuctionDto>(_mapper.Config).ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<AuctionDto>> GetAuctionById(Guid id)
    {
        var auction = await _context.Auctions
            // eager load Item properties
            .Include(a => a.Item)
            .FirstOrDefaultAsync(a => a.Id == id);
        // An auction without an item is broken data that cannot be projected.
        if (auction?.Item is null) return NotFound();
        // map to AuctionDto
        return _mapper.Map<AuctionDto>(auction);
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult<AuctionDto>> CreateAuction(CreateAuctionDto createAuctionDto)
    {
        var auction = _mapper.Map<Auction>(createAuctionDto);
        // will gives us the user's username
        auction.Seller = User.Identity.Name;

        _context.Auctions.Add(auction);
        // Happy path: publish AuctionCreated event
        var newAuction = _mapper.Map<AuctionDto>(auction);
        await _outbox.PublishAsync(_mapper.Map<AuctionCreated>(newAuction));
        var result = await SaveAndFlushAsync();

        if (!result)
        {
            return BadRequest("Could not save changes.");
        }

        return CreatedAtAction(nameof(GetAuctionById), new { auction.Id }, newAuction);
    }

    [Authorize]
    [HttpPut("{id}")]
    public async Task<ActionResult<AuctionDto>> UpdateAuction(Guid id, UpdateAuctionDto updateAuctionDto)
    {
        var auction = await _context.Auctions
        .Include(a => a.Item)
        .FirstOrDefaultAsync(x => x.Id == id);

        if (auction is null) return NotFound();
        if (auction.Seller != User.Identity.Name) return Forbid();
        if (auction.Item is null) return Conflict("Auction has no item and cannot be updated.");

        auction.Item.Make = updateAuctionDto.Make ?? auction.Item.Make;
        auction.Item.Model = updateAuctionDto.Model ?? auction.Item.Model;
        auction.Item.Color = updateAuctionDto.Color ?? auction.Item.Color;
        auction.Item.Mileage = updateAuctionDto.Mileage ?? auction.Item.Mileage;
        auction.Item.Year = updateAuctionDto.Year ?? auction.Item.Year;
        if (_context.ChangeTracker.HasChanges()) auction.UpdatedAt = DateTime.UtcNow;

        await _outbox.PublishAsync(_mapper.Map<AuctionUpdated>(auction));

        var result = await SaveAndFlushAsync();

        if (result) return Ok();
        return BadRequest("Problem saving changes.");
    }

    [Authorize]
    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteAuction(Guid id)
    {
        var auction = await _context.Auctions
            .Include(a => a.Item)
            .FirstOrDefaultAsync(a => a.Id == id);
        if (auction is null) return NotFound();

        if (auction.Seller != User.Identity.Name) return Forbid();
        // basic protection against deleting live auctions
        if (auction.Status is Status.Live) return BadRequest("Cannot delete live auction.");
        if (auction.AuctionEnd >= DateTime.UtcNow) return BadRequest("Cannot delete auction that has not ended.");

        _context.Auctions.Remove(auction);
        await _outbox.PublishAsync(new AuctionDeleted { Id = auction.Id.ToString() });

        var result = await SaveAndFlushAsync();
        return !result
          ? BadRequest("Could not save changes.")
          : Ok();
    }
}
