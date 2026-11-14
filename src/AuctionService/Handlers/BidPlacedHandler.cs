using AuctionService.Data;
using Contracts;

namespace AuctionService;

public static class BidPlacedHandler
{
    public static async Task Handle(BidPlaced message, AuctionDbContext dbContext)
    {
        Console.WriteLine("--> Consuming bid placed");

        var auction = await dbContext.Auctions.FindAsync(Guid.Parse(message.AuctionId));

        if (auction.CurrentHighBid == null
            || message.BidStatus.Contains("Accepted")
            && message.Amount > auction.CurrentHighBid)
        {
            auction.CurrentHighBid = message.Amount;
            await dbContext.SaveChangesAsync();
        }
    }
}
