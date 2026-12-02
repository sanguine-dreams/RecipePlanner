using System.ComponentModel.DataAnnotations;

namespace RecipePlanner.Models.RecipeViews;

public class CreateRecipeViewModel
{
    [Required]
    public string Name { get; set; }
    public string Instructions { get; set; }
    public List<IngredientLine> Lines { get; set; } = [];
}

public class IngredientLine
{
    public string? Name { get; set; }
    public decimal? Amount { get; set; }
    public Unit Unit { get; set; }
}
