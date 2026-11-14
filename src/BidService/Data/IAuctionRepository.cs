namespace BidService;

public interface IAuctionRepository
{
    Task<Auction> GetAuction(Guid id);
    Task CreateAuction(Auction auction);
    /// <returns>true only for the call that flipped the auction to finished.</returns>
    Task<bool> MarkAuctionFinished(Guid id);
}
