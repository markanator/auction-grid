using Contracts;

namespace BidService;

public static class CheckAuctionFinishedHandler
{
    public static async Task<AuctionFinished> Handle(
        CheckAuctionFinished message, IAuctionRepository auctions, IBidRepository bids)
    {
        var auction = await auctions.GetAuction(message.AuctionId);
        if (auction is null || auction.Finished) return null;
        if (!await auctions.MarkAuctionFinished(auction.Id)) return null;

        var winningBid = await bids.GetWinningBid(auction.Id);
        return new AuctionFinished
        {
            ItemSold = winningBid is not null,
            AuctionId = auction.Id.ToString(),
            Winner = winningBid?.Bidder,
            Amount = winningBid?.Amount,
            Seller = auction.Seller
        };
    }
}
