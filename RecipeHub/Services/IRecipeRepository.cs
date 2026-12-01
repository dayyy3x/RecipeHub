using RecipeHub.Models;

namespace RecipeHub.Services;

/// <summary>
/// Data access for recipes, including their ingredient and category links.
/// Controllers use this interface so they never talk to the database directly.
/// </summary>
public interface IRecipeRepository
{
    /// <summary>
    /// Saves a new recipe together with its RecipeIngredient and RecipeCategory rows.
    /// </summary>
    /// <param name="recipe">The recipe to add, with its link collections filled in.</param>
    /// <returns>The saved recipe, with its new RecipeId.</returns>
    Task<Recipe> CreateAsync(Recipe recipe);

    /// <summary>
    /// Reads one recipe with its author, ingredients and categories.
    /// </summary>
    /// <param name="id">The recipe's id.</param>
    /// <returns>The recipe, or null if there is no recipe with that id.</returns>
    Task<Recipe?> ReadAsync(int id);

    /// <summary>
    /// Reads every recipe, newest first, with authors and categories.
    /// </summary>
    /// <returns>All recipes.</returns>
    Task<ICollection<Recipe>> ReadAllAsync();

    /// <summary>
    /// Replaces a recipe's fields and its ingredient and category links.
    /// </summary>
    /// <param name="oldId">The id of the recipe to change.</param>
    /// <param name="recipe">The new values, with the new link collections.</param>
    Task UpdateAsync(int oldId, Recipe recipe);

    /// <summary>
    /// Deletes a recipe. Its ingredient, category and favorite links are removed with it.
    /// </summary>
    /// <param name="id">The id of the recipe to delete.</param>
    Task DeleteAsync(int id);

    /// <summary>
    /// Reads the recipes written by one user, newest first.
    /// </summary>
    /// <param name="userId">The author's user id.</param>
    /// <returns>That user's recipes.</returns>
    Task<ICollection<Recipe>> ReadByAuthorAsync(string userId);

    /// <summary>
    /// Reads the recipes a user has saved as favorites, most recently saved first.
    /// </summary>
    /// <param name="userId">The user's id.</param>
    /// <returns>The saved recipes.</returns>
    Task<ICollection<Recipe>> ReadFavoritesAsync(string userId);

    /// <summary>
    /// Gets just the ids of the recipes a user has saved, so cards can show a filled save icon.
    /// </summary>
    /// <param name="userId">The user's id, or null for a visitor.</param>
    /// <returns>The saved recipe ids (empty for a visitor).</returns>
    Task<HashSet<int>> ReadFavoriteIdsAsync(string? userId);
}
