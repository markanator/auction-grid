using Contracts;
using MapsterMapper;
using Wolverine;

namespace BidService;

public static class AuctionCreatedHandler
{
    public static async Task<object> Handle(AuctionCreated message, IAuctionRepository auctions, IMapper mapper)
    {
        await auctions.CreateAuction(mapper.Map<Auction>(message));

        var check = new CheckAuctionFinished(message.Id);
        var end = new DateTimeOffset(message.AuctionEnd.ToUniversalTime());
        return end <= DateTimeOffset.UtcNow ? check : check.ScheduledAt(end);
    }
}
