/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using AuctionService.Dtos;
using AuctionService.Entities;
using Contracts;
using Mapster;

namespace AuctionService;

public static class MappingConfig
{
    public static TypeAdapterConfig Create()
    {
        var config = new TypeAdapterConfig
        {
            RequireExplicitMapping = true,
            RequireDestinationMemberSource = true,
        };

        config.NewConfig<Auction, AuctionDto>()
            .Map(d => d.SoldAmount, s => s.SoldAmount ?? 0)
            .Map(d => d.CurrentHighBid, s => s.CurrentHighBid ?? 0)
            .Map(d => d.Status, s => s.Status.ToString())
            .Map(d => d.Make, s => s.Item.Make)
            .Map(d => d.Model, s => s.Item.Model)
            .Map(d => d.Year, s => s.Item.Year)
            .Map(d => d.Color, s => s.Item.Color)
            .Map(d => d.Mileage, s => s.Item.Mileage)
            .Map(d => d.ImageUrl, s => s.Item.ImageUrl);

        config.NewConfig<CreateAuctionDto, Auction>()
            .Map(d => d.Item, s => s)
            .Ignore(d => d.Id, d => d.Seller, d => d.Winner, d => d.SoldAmount, d => d.CurrentHighBid,
                d => d.CreatedAt, d => d.UpdatedAt, d => d.Status);

        config.NewConfig<CreateAuctionDto, Item>()
            .Ignore(d => d.Id, d => d.Auction, d => d.AuctionId);

        config.NewConfig<AuctionDto, AuctionCreated>();
        config.NewConfig<Auction, AuctionUpdated>()
            .Map(d => d.Id, s => s.Id.ToString())
            .Map(d => d.Make, s => s.Item.Make)
            .Map(d => d.Model, s => s.Item.Model)
            .Map(d => d.Year, s => s.Item.Year)
            .Map(d => d.Color, s => s.Item.Color)
            .Map(d => d.Mileage, s => s.Item.Mileage);

        config.Compile();
        config.CompileProjection(typeof(Auction), typeof(AuctionDto));
        return config;
    }
}
