namespace RecipeHub.Models;

/// <summary>
/// Join entity between a user and a recipe they saved as a favorite.
/// </summary>
public class UserFavorite
{
    /// <summary>Part of the composite key: the user who saved the recipe.</summary>
    public string UserId { get; set; } = string.Empty;

    /// <summary>The user who saved the recipe.</summary>
    public ApplicationUser? User { get; set; }

    /// <summary>Part of the composite key: the saved recipe.</summary>
    public int RecipeId { get; set; }

    /// <summary>The saved recipe.</summary>
    public Recipe? Recipe { get; set; }

    /// <summary>When the recipe was saved.</summary>
    public DateTime SavedDate { get; set; } = DateTime.Now;
}
