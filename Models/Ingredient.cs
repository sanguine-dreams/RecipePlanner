namespace RecipePlanner.Models;

public class Ingredient
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public Unit Unit { get; set; }
}

public enum Unit
{
    Grams,
    Milliliters,
    Singles,
}
