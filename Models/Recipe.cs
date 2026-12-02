namespace RecipePlanner.Models;

public class Recipe : IHouseholdOwned
{
    public Guid Id {get; set;}
    public Guid HouseholdId { get; set; }
    public string Name {get; set;}
    public string Instructions {get; set;}
    public List<Measure> Ingredients {get; set;}
}

public class Measure
{       
    public Ingredient Ingredient {get; set;}
    public decimal Amount {get; set;}
}