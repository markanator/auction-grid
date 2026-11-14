using Contracts;
using SearchService.Models;

namespace SearchService;

public class BidPlacedHandler
{
    private readonly ISearchIndexService _index;

    public BidPlacedHandler(ISearchIndexService index)
    {
        _index = index;
    }

    public async Task Handle(BidPlaced message)
    {
        Console.WriteLine("--> Consuming bid placed");

        var auction = await _index.GetAsync(message.AuctionId)
            ?? throw new InvalidOperationException($"Auction {message.AuctionId} is not indexed yet");

        if (message.BidStatus.Contains("Accepted") && message.Amount > auction.CurrentHighBid)
        {
            await _index.UpdateAsync(new CurrentHighBidPatch(message.AuctionId, message.Amount));
        }
    }
}
