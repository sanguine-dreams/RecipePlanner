using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RecipePlanner.Data;
using RecipePlanner.Models;
using RecipePlanner.Models.AccountViews;

namespace RecipePlanner.Controllers;

[AllowAnonymous]
public class AccountController(AppDbContext db, UserManager<AppUser> users, SignInManager<AppUser> signIn)
    : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // The email is used as the username. lockoutOnFailure slows down password guessing.
        var result = await signIn.PasswordSignInAsync(
            model.Email.Trim(), model.Password, model.RememberMe, lockoutOnFailure: true);

        if (result.Succeeded)
        {
            return BackTo(returnUrl);
        }

        // Same message for "no such email" and "wrong password", so the form doesn't reveal which emails exist
        ModelState.AddModelError("", result.IsLockedOut
            ? "Too many wrong attempts. Try again in a few minutes."
            : "That email and password don't match.");
        return View(model);
    }

    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new RegisterViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var email = model.Email.Trim();

        // Household + account + claiming old data happen together, or not at all
        await using var transaction = await db.Database.BeginTransactionAsync();

        // Every account starts with its own household
        var household = new Household { Name = "My kitchen", CreatedAt = DateTime.Now };
        db.Households.Add(household);
        await db.SaveChangesAsync();

        var user = new AppUser { UserName = email, Email = email, HouseholdId = household.Id };
        var created = await users.CreateAsync(user, model.Password);
        if (!created.Succeeded)
        {
            foreach (var error in created.Errors)
            {
                ModelState.AddModelError("", error.Description);
            }
            return View(model); // transaction is disposed without commit, so the household is rolled back too
        }

        // Rows from before accounts existed have no household (all zeros). The first account claims them.
        // IgnoreQueryFilters is needed because the filter would otherwise hide exactly these rows.
        await db.Recipes.IgnoreQueryFilters().Where(r => r.HouseholdId == Guid.Empty)
            .ExecuteUpdateAsync(s => s.SetProperty(r => r.HouseholdId, household.Id));
        await db.Ingredients.IgnoreQueryFilters().Where(i => i.HouseholdId == Guid.Empty)
            .ExecuteUpdateAsync(s => s.SetProperty(i => i.HouseholdId, household.Id));
        await db.Rotation.IgnoreQueryFilters().Where(e => e.HouseholdId == Guid.Empty)
            .ExecuteUpdateAsync(s => s.SetProperty(e => e.HouseholdId, household.Id));

        await transaction.CommitAsync();

        await signIn.SignInAsync(user, isPersistent: true);
        return BackTo(returnUrl);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signIn.SignOutAsync();
        return RedirectToAction(nameof(Login));
    }

    // Only follow returnUrl if it points inside this site, so a crafted link can't bounce people elsewhere
    private IActionResult BackTo(string? returnUrl) =>
        Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction("Index", "Rotation");
}
