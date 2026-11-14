/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using Contracts;

namespace SearchService;

public class AuctionDeletedHandler
{
    private readonly ISearchIndexService _index;

    public AuctionDeletedHandler(ISearchIndexService index)
    {
        _index = index;
    }

    public async Task Handle(AuctionDeleted message)
    {
        Console.WriteLine("--> Consuming AuctionDeleted: " + message.Id);

        await _index.DeleteAsync(message.Id);
    }
}
