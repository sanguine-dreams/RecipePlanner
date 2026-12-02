using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RecipePlanner.Models;

namespace RecipePlanner.Data;

// IdentityDbContext adds the account tables (users, logins, roles...) next to our own.
public class AppDbContext(DbContextOptions<AppDbContext> options, ICurrentHousehold current)
    : IdentityDbContext<AppUser>(options)
{
    public DbSet<Household> Households => Set<Household>();
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<RotationEntry> Rotation => Set<RotationEntry>();

    // Read fresh for every query the filters run, so each request sees its own household.
    // Guid.Empty when nobody is signed in, which matches no rows.
    private Guid CurrentHouseholdId => current.Id ?? Guid.Empty;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Identity's own table setup has to run first
        base.OnModelCreating(modelBuilder);

        modelBuilder
            .Entity<Recipe>()
            .OwnsMany(
                r => r.Ingredients,
                measurement =>
                {
                    measurement.WithOwner().HasForeignKey("RecipeId");
                    measurement.Property<int>("Id");
                    measurement.HasKey("Id");
                    measurement.HasOne(m => m.Ingredient).WithMany();
                }
            );

        modelBuilder.Entity<RotationEntry>().HasIndex(r => r.RecipeId).IsUnique();

        modelBuilder
            .Entity<AppUser>()
            .HasOne(u => u.Household)
            .WithMany(h => h.Members)
            .HasForeignKey(u => u.HouseholdId);

        // Global query filters: every query on these tables silently gets "WHERE HouseholdId = <mine>".
        // A tampered recipeId from another household simply isn't found.
        // HouseholdId on these tables is a plain indexed column, not a foreign key, so rows from before
        // accounts existed (HouseholdId all zeros) can sit there until the first account claims them.
        modelBuilder.Entity<Recipe>().HasQueryFilter(r => r.HouseholdId == CurrentHouseholdId);
        modelBuilder.Entity<Ingredient>().HasQueryFilter(i => i.HouseholdId == CurrentHouseholdId);
        modelBuilder.Entity<RotationEntry>().HasQueryFilter(e => e.HouseholdId == CurrentHouseholdId);

        modelBuilder.Entity<Recipe>().HasIndex(r => r.HouseholdId);
        modelBuilder.Entity<Ingredient>().HasIndex(i => i.HouseholdId);
        modelBuilder.Entity<RotationEntry>().HasIndex(e => e.HouseholdId);
    }

    // New household-owned rows get the signed-in household stamped on them,
    // so controllers never have to remember to set it.
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        if (current.Id is Guid householdId)
        {
            foreach (var entry in ChangeTracker.Entries<IHouseholdOwned>())
            {
                if (entry.State == EntityState.Added && entry.Entity.HouseholdId == Guid.Empty)
                {
                    entry.Entity.HouseholdId = householdId;
                }
            }
        }

        return base.SaveChangesAsync(cancellationToken);
    }
}
