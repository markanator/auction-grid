/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using Contracts;
using MapsterMapper;
using SearchService.Models;

namespace SearchService;

public class AuctionCreatedHandler
{
    private readonly IMapper _mapper;
    private readonly ISearchIndexService _index;

    public AuctionCreatedHandler(IMapper mapper, ISearchIndexService index)
    {
        _mapper = mapper;
        _index = index;
    }

    public async Task Handle(AuctionCreated message)
    {
        Console.WriteLine("--> Consuming auction created: " + message.Id);
        var item = _mapper.Map<Item>(message);
        await _index.UpsertAsync([item]);
    }
}
