namespace RecipePlanner.Models.RecipeViews;

public class RotationViewModel
{
    // This week: the recipes in rotation
    public List<RecipeItem> Recipes { get; set; } = [];

    // Every recipe, always shown; TimesPerWeek is 0 for ones not in this week
    public List<RecipeItem> AllRecipes { get; set; } = [];

    public List<IngredientLine> Needed { get; set; } = [];
}

public class RecipeItem
{
    public Guid RecipeId { get; set; }
    public string Name { get; set; } = "";
    public string Instructions { get; set; } = "";
    public int TimesPerWeek { get; set; }
    public List<IngredientLine> ingredientLines { get; set; } = [];
}
