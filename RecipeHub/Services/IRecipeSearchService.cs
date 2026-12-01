using RecipeHub.Models;

namespace RecipeHub.Services;

/// <summary>
/// Finds recipes by name, category and ingredient (story flow F02).
/// </summary>
public interface IRecipeSearchService
{
    /// <summary>
    /// Searches recipes. Every filter is optional; filters that are given must all match.
    /// </summary>
    /// <param name="term">Text to look for in the title, description or ingredient names.</param>
    /// <param name="categoryId">Only recipes in this category (0 or null for any).</param>
    /// <param name="ingredientId">Only recipes that use this ingredient (0 or null for any).</param>
    /// <returns>The matching recipes, newest first.</returns>
    Task<ICollection<Recipe>> SearchAsync(string? term, int? categoryId, int? ingredientId);
}
