/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using Contracts;
using SearchService.Models;

namespace SearchService;

public class AuctionUpdatedHandler
{
    private readonly ISearchIndexService _index;

    public AuctionUpdatedHandler(ISearchIndexService index)
    {
        _index = index;
    }

    public async Task Handle(AuctionUpdated message)
    {
        Console.WriteLine("--> Consuming auction updated: " + message.Id);

        await _index.UpdateAsync(new AuctionDetailsPatch(
            message.Id, message.Make, message.Model, message.Year, message.Color, message.Mileage));
    }
}
