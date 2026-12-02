namespace RecipePlanner.Models;

// Marks a table whose rows belong to a household. AppDbContext uses it to
// filter every query to the signed-in household and to stamp new rows on save.
public interface IHouseholdOwned
{
    Guid HouseholdId { get; set; }
}
