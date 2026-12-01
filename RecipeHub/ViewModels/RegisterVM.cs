using System.ComponentModel.DataAnnotations;

namespace RecipeHub.ViewModels;

/// <summary>
/// The data a visitor enters on the register form.
/// </summary>
public class RegisterVM
{
    /// <summary>The name other cooks will see, for example "Maya Chen".</summary>
    [Required(ErrorMessage = "Tell us what to call you.")]
    [StringLength(60)]
    [Display(Name = "Your name")]
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>The email used to log in.</summary>
    [Required(ErrorMessage = "Enter your email address.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [Display(Name = "Email address")]
    public string Email { get; set; } = string.Empty;

    /// <summary>The new password. The rules are set in Program.cs.</summary>
    [Required(ErrorMessage = "Choose a password.")]
    [StringLength(100, MinimumLength = 8, ErrorMessage = "Use at least 8 characters.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    /// <summary>The password typed a second time, to catch typos.</summary>
    [Required(ErrorMessage = "Type your password again.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "The passwords don't match.")]
    [Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
