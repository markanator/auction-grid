using System.Security.Claims;
using Duende.IdentityModel;
using Duende.IdentityServer.Models;
using Duende.IdentityServer.Services;
using IdentityService.Models;
using Microsoft.AspNetCore.Identity;

namespace IdentityService;

public class CustomProfileService : IProfileService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public CustomProfileService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task GetProfileDataAsync(ProfileDataRequestContext context, CancellationToken ct)
    {
        var user = await _userManager.GetUserAsync(context.Subject);
        if (user == null) return;

        var existingClaims = await _userManager.GetClaimsAsync(user);

        context.IssuedClaims.Add(new Claim("username", user.UserName!));

        var fullName = existingClaims.FirstOrDefault(x => x.Type == JwtClaimTypes.Name);
        if (fullName != null)
        {
            context.IssuedClaims.Add(fullName);
        }
    }

    public Task IsActiveAsync(IsActiveContext context, CancellationToken ct)
    {
        return Task.CompletedTask;
    }
}
