using AuctionService.Data;
using Contracts;

namespace AuctionService;

public static class AuctionFinishedHandler
{
    public static async Task Handle(AuctionFinished message, AuctionDbContext dbContext)
    {
        Console.WriteLine("--> Consuming auction finished");

        var auction = await dbContext.Auctions.FindAsync(Guid.Parse(message.AuctionId));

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
