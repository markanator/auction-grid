using AuctionService.Data;
using Contracts;

namespace AuctionService;

public static class BidPlacedHandler
{
    public static async Task Handle(BidPlaced message, AuctionDbContext dbContext)
    {
        Console.WriteLine("--> Consuming bid placed");

        var auction = await dbContext.Auctions.FindAsync(Guid.Parse(message.AuctionId));
        // A deleted auction does not come back, so a retry or a dead letter gains nothing.
        if (auction is null)
        {
            Console.WriteLine($"--> Ignoring bid placed for missing auction {message.AuctionId}");
            return;
        }

        if (message.BidStatus is "Accepted" or "AcceptedBelowReserve"
            && (auction.CurrentHighBid == null || message.Amount > auction.CurrentHighBid))
        {
            auction.CurrentHighBid = message.Amount;
            await dbContext.SaveChangesAsync();
        }
    }
}
