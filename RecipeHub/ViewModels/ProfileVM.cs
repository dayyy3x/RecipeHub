using RecipeHub.Models;

namespace RecipeHub.ViewModels;

/// <summary>
/// What the profile page shows: the user, their recipes and their favorites.
/// </summary>
public class ProfileVM
{
    /// <summary>The logged-in user.</summary>
    public ApplicationUser User { get; set; } = new();

    /// <summary>Recipes the user wrote.</summary>
    public ICollection<Recipe> MyRecipes { get; set; } = new List<Recipe>();

    /// <summary>Recipes the user saved.</summary>
    public ICollection<Recipe> MyFavorites { get; set; } = new List<Recipe>();

    /// <summary>The tab to show first: "recipes" or "favorites".</summary>
    public string ActiveTab { get; set; } = "recipes";
}
