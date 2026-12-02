using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipePlanner.Data;
using RecipePlanner.Models;
using RecipePlanner.Models.RecipeViews;

namespace RecipePlanner.Controllers;

public class RotationController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var rotation = await db
            .Rotation.AsNoTracking()
            .Include(r => r.Recipe)
                .ThenInclude(i => i.Ingredients)
                    .ThenInclude(m => m.Ingredient)
            .OrderBy(r => r.Recipe.Name)
            .ToListAsync();

        // Every recipe; the ones in this week get their count so the card can show it
        var allRecipes = await db
            .Recipes.AsNoTracking()
            .Include(r => r.Ingredients)
                .ThenInclude(m => m.Ingredient)
            .OrderBy(r => r.Name)
            .ToListAsync();
        var counts = rotation.ToDictionary(r => r.RecipeId, r => r.TimesPerWeek);

        // What you need: every ingredient amount × how often its recipe is cooked, added up per ingredient
        var needed = rotation
            .SelectMany(entry =>
                entry.Recipe.Ingredients.Select(m => new
                {
                    m.Ingredient,
                    Amount = m.Amount * entry.TimesPerWeek,
                })
            )
            .GroupBy(x => x.Ingredient.Id)
            .Select(g => new IngredientLine
            {
                Name = g.First().Ingredient.Name,
                Unit = g.First().Ingredient.Unit,
                Amount = g.Sum(x => x.Amount),
            })
            .OrderBy(l => l.Name)
            .ToList();

        var model = new RotationViewModel
        {
            Recipes = rotation.Select(r => ToItem(r.Recipe, r.TimesPerWeek)).ToList(),
            AllRecipes = allRecipes.Select(r => ToItem(r, counts.GetValueOrDefault(r.Id))).ToList(),
            Needed = needed,
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(Guid recipeId)
    {
        if (!await db.Recipes.AnyAsync(r => r.Id == recipeId))
        {
            return RedirectToAction(nameof(Index));
        }

        // One more meal: first press adds the recipe at 1, every press after adds 1
        var entry = await db.Rotation.FirstOrDefaultAsync(r => r.RecipeId == recipeId);
        if (entry is null)
        {
            db.Rotation.Add(new RotationEntry { RecipeId = recipeId, TimesPerWeek = 1 });
        }
        else
        {
            entry.TimesPerWeek++;
        }

        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Change(Guid recipeId, int by)
    {
        if (by is not (1 or -1))
        {
            return RedirectToAction(nameof(Index));
        }

        var entry = await db.Rotation.FirstOrDefaultAsync(r => r.RecipeId == recipeId);
        if (entry is not null)
        {
            entry.TimesPerWeek += by;

            // − on a 1× note takes it out of this week
            if (entry.TimesPerWeek < 1)
            {
                db.Rotation.Remove(entry);
            }

            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private static RecipeItem ToItem(Recipe recipe, int timesPerWeek) =>
        new()
        {
            RecipeId = recipe.Id,
            Name = recipe.Name,
            Instructions = recipe.Instructions,
            TimesPerWeek = timesPerWeek,
            ingredientLines = recipe
                .Ingredients.Select(m => new IngredientLine
                {
                    Name = m.Ingredient.Name,
                    Amount = m.Amount,
                    Unit = m.Ingredient.Unit,
                })
                .ToList(),
        };
}
