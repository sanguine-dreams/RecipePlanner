using Microsoft.EntityFrameworkCore;
using RecipePlanner.Models;

namespace RecipePlanner.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();
    public DbSet<RotationEntry> Rotation => Set<RotationEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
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
    }
}
