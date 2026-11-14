using Contracts;
using MapsterMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Wolverine;

namespace BidService;

[ApiController]
[Route("api/[controller]")]
public class BidsController(
    IAuctionRepository auctions,
    IBidRepository bids,
    IMapper mapper,
    IMessageBus bus) : ControllerBase
{
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<BidDto>> PlaceBid(Guid auctionId, int amount)
    {
        var auction = await auctions.GetAuction(auctionId);

        if (auction == null)
        {
            return NotFound();
        }

        if (auction.Seller == User.Identity.Name)
        {
            return BadRequest("You cannot bid on your own auction");
        }

        var bid = new Bid
        {
            Amount = amount,
            AuctionId = auctionId,
            Bidder = User.Identity.Name
        };

        if (auction.AuctionEnd < DateTime.UtcNow)
        {
            bid.BidStatus = BidStatus.Finished;
        }
        else
        {
            var highBid = await bids.GetHighestBid(auctionId);

            if (highBid != null && amount <= highBid.Amount)
            {
                bid.BidStatus = BidStatus.TooLow;
            }
            else
            {
                bid.BidStatus = amount > auction.ReservePrice
                    ? BidStatus.Accepted
                    : BidStatus.AcceptedBelowReserve;
            }
        }

        await bids.InsertBid(bid);

        await bus.PublishAsync(mapper.Map<BidPlaced>(bid));

        return Ok(mapper.Map<BidDto>(bid));
    }

    [HttpGet("{auctionId}")]
    public async Task<ActionResult<List<BidDto>>> GetBidsForAuction(Guid auctionId)
    {
        var found = await bids.GetBidsForAuction(auctionId);
        return found.Select(mapper.Map<BidDto>).ToList();
    }
}
