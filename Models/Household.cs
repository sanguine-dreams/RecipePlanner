namespace RecipePlanner.Models;

// Everything (recipes, ingredients, the meal plan) belongs to a household.
// Every account gets its own one on sign-up; a shared household is just one with more members.
public class Household
{
    public Guid Id { get; set; }
    public string Name { get; set; } = "";
    public DateTime CreatedAt { get; set; }
    public List<AppUser> Members { get; set; } = [];
}
