/*
 *   Copyright (c) 2023 Mark Ambrocio <wowmarkambro@gmail.com>
 *   All rights reserved.
 */
using System.Security.Claims;
using Duende.IdentityModel;
using IdentityService.Data;
using IdentityService.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace IdentityService;

public class SeedData
{
    public static void EnsureSeedData(WebApplication app)
    {
        using var scope = app.Services.GetRequiredService<IServiceScopeFactory>().CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate();

        var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        if (userMgr.Users.Any()) return;

        var mark = userMgr.FindByNameAsync("mark").Result;
        if (mark == null)
        {
            mark = new ApplicationUser
            {
                UserName = "mark",
                Email = "Markambro@email.com",
                EmailConfirmed = true,
            };
            var result = userMgr.CreateAsync(mark, "Pass123!").Result;
            if (!result.Succeeded)
            {
                throw new Exception(result.Errors.First().Description);
            }

            result = userMgr.AddClaimsAsync(mark, new Claim[]{
                            new Claim(JwtClaimTypes.Name, "Mark Ambro"),
                        }).Result;
            if (!result.Succeeded)
            {
                throw new Exception(result.Errors.First().Description);
            }
            Log.Debug("mark created");
        }
        else
        {
            Log.Debug("mark already exists");
        }

        var lore = userMgr.FindByNameAsync("lore").Result;
        if (lore == null)
        {
            lore = new ApplicationUser
            {
                UserName = "lore",
                Email = "LoreAmbro@email.com",
                EmailConfirmed = true
            };
            var result = userMgr.CreateAsync(lore, "Pass123!").Result;
            if (!result.Succeeded)
            {
                throw new Exception(result.Errors.First().Description);
            }

            result = userMgr.AddClaimsAsync(lore, new Claim[]{
                            new Claim(JwtClaimTypes.Name, "Lore Ambro"),
                        }).Result;
            if (!result.Succeeded)
            {
                throw new Exception(result.Errors.First().Description);
            }
            Log.Debug("lore created");
        }
        else
        {
            Log.Debug("lore already exists");
        }
    }
}
