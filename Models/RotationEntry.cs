namespace RecipePlanner.Models;

public class RotationEntry : IHouseholdOwned
{
    public Guid Id { get; set; }
    public Guid HouseholdId { get; set; }
    public Guid RecipeId { get; set; }
    public Recipe Recipe { get; set; }
    public int TimesPerWeek { get; set; }
}
