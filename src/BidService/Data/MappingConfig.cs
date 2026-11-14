using Contracts;
using Mapster;

namespace BidService;

public static class MappingConfig
{
    public static TypeAdapterConfig Create()
    {
        var config = new TypeAdapterConfig();

        config.NewConfig<AuctionCreated, Auction>()
            .Map(d => d.Id, s => s.Id)
            .Map(d => d.Seller, s => s.Seller)
            .Map(d => d.AuctionEnd, s => s.AuctionEnd)
            .Map(d => d.ReservePrice, s => s.ReservePrice)
            .Ignore(d => d.Finished);

        config.NewConfig<Bid, BidDto>()
            .Map(d => d.Id, s => s.Id.ToString())
            .Map(d => d.AuctionId, s => s.AuctionId.ToString())
            .Map(d => d.BidStatus, s => s.BidStatus.ToString());

        config.NewConfig<Bid, BidPlaced>()
            .Map(d => d.Id, s => s.Id.ToString())
            .Map(d => d.AuctionId, s => s.AuctionId.ToString())
            .Map(d => d.BidStatus, s => s.BidStatus.ToString());

        config.Compile();
        return config;
    }
}
