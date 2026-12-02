using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipePlanner.Data;
using RecipePlanner.Models;
using RecipePlanner.Models.RecipeViews;

namespace RecipePlanner.Controllers;

public class RecipesController(AppDbContext db) : Controller
{
    [HttpGet]
    public IActionResult Create()
    {
        var model = new CreateRecipeViewModel();
        for (var i = 0; i < 8; i++)
        {
            model.Lines.Add(new IngredientLine());
        }
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateRecipeViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }
        var names = model
            .Lines.Where(l => !string.IsNullOrWhiteSpace(l.Name))
            .Select(l => l.Name!.Trim().ToLower())
            .Distinct()
            .ToList();

        var known = await db
            .Ingredients.Where(i => names.Contains(i.Name.ToLower()))
            .ToDictionaryAsync(i => i.Name.ToLower());

        var recipe = new Recipe
        {
            Name = model.Name.Trim(),
            Instructions = model.Instructions ?? "",
            Ingredients = [],
        };

        for (var i = 0; i < model.Lines.Count; i++)
        {
            var line = model.Lines[i];
            if (string.IsNullOrWhiteSpace(line.Name))
            {
                continue;
            }

            if (line.Amount is null or <= 0)
            {
                ModelState.AddModelError(
                    $"Lines[{i}].Amount",
                    $"{line.Name.Trim()} needs an amount."
                );
                continue;
            }

            var key = line.Name.Trim().ToLower();

            if (!known.TryGetValue(key, out var ingredient))
            {
                ingredient = new Ingredient { Name = line.Name.Trim(), Unit = line.Unit };
                db.Ingredients.Add(ingredient);
                known[key] = ingredient;
            }
            else if (ingredient.Unit != line.Unit)
            {
                ModelState.AddModelError(
                    $"Lines[{i}].Unit",
                    $"{ingredient.Name} is measured in {ingredient.Unit}."
                );
                continue;
            }

            recipe.Ingredients.Add(
                new Measure { Ingredient = ingredient, Amount = line.Amount.Value }
            );
        }

        db.Recipes.Add(recipe);
        await db.SaveChangesAsync();

        return RedirectToAction("Index", "Rotation");
    }
}
