using System.ComponentModel.DataAnnotations;

namespace RecipePlanner.Models.AccountViews;

public class LoginViewModel
{
    [Required, Display(Name = "Username")]
    public string UserName { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Keep me signed in")]
    public bool RememberMe { get; set; } = true;
}

public class RegisterViewModel
{
    // Letters, digits, dot, dash, underscore. Kept plain so it's easy to type when someone invites you.
    [Required, Display(Name = "Username")]
    [RegularExpression(@"^[a-zA-Z0-9._-]{3,32}$", ErrorMessage = "3–32 characters: letters, numbers, . _ -")]
    public string UserName { get; set; } = "";

    [Required, DataType(DataType.Password), MinLength(8, ErrorMessage = "Use at least 8 characters.")]
    public string Password { get; set; } = "";

    [Required, DataType(DataType.Password), Display(Name = "Password again")]
    [Compare(nameof(Password), ErrorMessage = "The two passwords don't match.")]
    public string ConfirmPassword { get; set; } = "";
}
