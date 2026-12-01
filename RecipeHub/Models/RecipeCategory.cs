namespace RecipeHub.Models;

/// <summary>
/// Join entity between Recipe and Category, so one recipe can be in several categories.
/// </summary>
public class RecipeCategory
{
    /// <summary>Part of the composite key: the recipe.</summary>
    public int RecipeId { get; set; }

    /// <summary>The recipe in the category.</summary>
    public Recipe? Recipe { get; set; }

    /// <summary>Part of the composite key: the category.</summary>
    public int CategoryId { get; set; }

    /// <summary>The category the recipe is in.</summary>
    public Category? Category { get; set; }
}
