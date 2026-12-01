using System.ComponentModel.DataAnnotations;

namespace RecipeHub.ViewModels;

/// <summary>
/// The data a user enters on the login form.
/// </summary>
public class LoginVM
{
    /// <summary>The account's email address.</summary>
    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;

    /// <summary>The account's password.</summary>
    [Required(ErrorMessage = "Enter your password.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    /// <summary>Keeps the user logged in after the browser closes.</summary>
    [Display(Name = "Keep me logged in")]
    public bool RememberMe { get; set; }

    /// <summary>The page to go back to after logging in, for example a recipe the user wanted to save.</summary>
    public string? ReturnUrl { get; set; }
}
