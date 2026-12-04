using AuctionService.Data;
using Contracts;

namespace AuctionService;

public static class AuctionFinishedHandler
{
    public static async Task Handle(AuctionFinished message, AuctionDbContext dbContext)
    {
        Console.WriteLine("--> Consuming auction finished");

        var auction = await dbContext.Auctions.FindAsync(Guid.Parse(message.AuctionId));
        // A deleted auction does not come back, so a retry or a dead letter gains nothing.
        if (auction is null)
        {
            Console.WriteLine($"--> Ignoring auction finished for missing auction {message.AuctionId}");
            return;
        }

        if (message.ItemSold)
        {
            auction.Winner = message.Winner;
            auction.SoldAmount = message.Amount;
        }

        auction.Status = auction.SoldAmount > auction.ReservePrice
            ? Status.Finished : Status.ReserveNotMet;

        await dbContext.SaveChangesAsync();
    }
}
