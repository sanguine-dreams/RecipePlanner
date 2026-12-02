namespace RecipePlanner.Models;

public class Ingredient : IHouseholdOwned
{
    public Guid Id { get; set; }
    public Guid HouseholdId { get; set; }
    public string Name { get; set; }
    public Unit Unit { get; set; }
}

public enum Unit
{
    Grams,
    Milliliters,
    Singles,
}
