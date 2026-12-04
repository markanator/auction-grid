/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using Contracts;
using Mapster;
using SearchService.Models;

namespace SearchService;

public static class MappingConfig
{
    public static TypeAdapterConfig Create()
    {
        var config = new TypeAdapterConfig
        {
            RequireExplicitMapping = true,
            RequireDestinationMemberSource = true,
        };

        config.NewConfig<AuctionCreated, Item>();

        config.Compile();
        return config;
    }
}
