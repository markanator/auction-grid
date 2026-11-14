namespace BidService;

public class Auction
{
    public Guid Id { get; set; }
    public DateTime AuctionEnd { get; set; }
    public string Seller { get; set; } = string.Empty;
    public int ReservePrice { get; set; }
    public bool Finished { get; set; }
}
