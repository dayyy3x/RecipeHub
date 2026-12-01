using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace RecipeHub.Models;

/// <summary>
/// A person who has an account on RecipeHub. Extends the built-in Identity user
/// with the extra profile fields the app shows on recipes and the profile page.
/// </summary>
public class ApplicationUser : IdentityUser
{
    /// <summary>The name shown on recipe cards and the profile page, e.g. "Maya Chen".</summary>
    [Required, StringLength(60)]
    [Display(Name = "Display name")]
    public string DisplayName { get; set; } = string.Empty;

    /// <summary>A short line about the cook shown on their profile.</summary>
    [StringLength(160)]
    public string? Bio { get; set; }

    /// <summary>Recipes this user has written.</summary>
    public ICollection<Recipe> Recipes { get; set; } = new List<Recipe>();

    /// <summary>Recipes this user has saved as favorites.</summary>
    public ICollection<UserFavorite> Favorites { get; set; } = new List<UserFavorite>();

    /// <summary>
    /// Builds the two-letter initials used in the avatar circle,
    /// for example "Maya Chen" becomes "MC".
    /// </summary>
    public string Initials => MakeInitials(DisplayName);

    /// <summary>
    /// Turns a display name into one or two capital letters.
    /// </summary>
    /// <param name="name">The display name to shorten.</param>
    /// <returns>The initials, or "?" when the name is empty.</returns>
    public static string MakeInitials(string? name)
    {
        var parts = (name ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 0) return "?";
        if (parts.Length == 1) return parts[0].Substring(0, 1).ToUpper();
        return (parts[0].Substring(0, 1) + parts[parts.Length - 1].Substring(0, 1)).ToUpper();
    }
}
