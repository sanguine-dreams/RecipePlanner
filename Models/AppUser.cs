using Microsoft.AspNetCore.Identity;

namespace RecipePlanner.Models;

// An account. IdentityUser already brings the email, password hash, lockout counters and so on;
// the only thing added here is which household the person belongs to.
public class AppUser : IdentityUser
{
    public Guid HouseholdId { get; set; }
    public Household Household { get; set; } = null!;
}
