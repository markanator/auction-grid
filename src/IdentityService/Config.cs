/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using Duende.IdentityServer.Models;

namespace IdentityService;

public static class Config
{
    public static IEnumerable<IdentityResource> IdentityResources =>
        new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Profile(),
        };

    public static IEnumerable<ApiScope> ApiScopes =>
        new ApiScope[]
        {
            new ApiScope("auctionApp", "Auction App Full Access"),
        };

    public static IEnumerable<Client> Clients =>
        new Client[]
        {
            // TODO: ONLY FOR DEVELOPMENT, REMOVE FOR PRODUCTION
            new Client{
                ClientId = "postman",
                ClientName = "Postman",
                AllowedScopes = {"openid", "profile", "auctionApp"},
                RedirectUris = { "https://www.getpostman.com/oauth2/callback" },
                ClientSecrets = new[] { new Secret("super-duper-secret".Sha256()) },
                AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
            }
        };
}
