namespace BidService;

public interface IBidRepository
{
    Task<Bid> GetHighestBid(Guid auctionId);
    Task<Bid> GetWinningBid(Guid auctionId);
    Task<List<Bid>> GetBidsForAuction(Guid auctionId);
    Task InsertBid(Bid bid);
}
