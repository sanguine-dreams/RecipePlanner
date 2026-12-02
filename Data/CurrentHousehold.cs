using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using RecipePlanner.Models;

namespace RecipePlanner.Data;

// Which household the current request belongs to, read from the login cookie.
// Null when nobody is signed in (login page, design-time tools like dotnet ef).
public interface ICurrentHousehold
{
    Guid? Id { get; }
}

public class CurrentHousehold(IHttpContextAccessor http) : ICurrentHousehold
{
    public const string ClaimType = "household";

    public Guid? Id =>
        Guid.TryParse(http.HttpContext?.User.FindFirstValue(ClaimType), out var id) ? id : null;
}

// Runs at sign-in: puts the user's HouseholdId into the login cookie as a claim,
// so later requests know the household without a database lookup.
public class HouseholdClaimsFactory(UserManager<AppUser> users, IOptions<IdentityOptions> options)
    : UserClaimsPrincipalFactory<AppUser>(users, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(AppUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        identity.AddClaim(new Claim(CurrentHousehold.ClaimType, user.HouseholdId.ToString()));
        return identity;
    }
}
