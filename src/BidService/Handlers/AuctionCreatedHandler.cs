using Contracts;
using MongoDB.Entities;

namespace BidService;

public static class AuctionCreatedHandler
{
    public static async Task Handle(AuctionCreated message)
    {
        var auction = new Auction
        {
            ID = message.Id.ToString(),
            Seller = message.Seller,
            AuctionEnd = message.AuctionEnd,
            ReservePrice = message.ReservePrice
        };

        await auction.SaveAsync();
    }
}
