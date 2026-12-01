using RecipeHub.Models;

namespace RecipeHub.Services;

/// <summary>
/// Data access for saved recipes (the UserFavorite join table).
/// </summary>
public interface IFavoriteRepository
{
    /// <summary>
    /// Saves a recipe for a user. Saving twice does nothing the second time.
    /// </summary>
    /// <param name="userId">The user's id.</param>
    /// <param name="recipeId">The recipe's id.</param>
    /// <returns>The favorite row.</returns>
    Task<UserFavorite> CreateAsync(string userId, int recipeId);

    /// <summary>
    /// Reads a user's favorites, most recently saved first, with each recipe.
    /// </summary>
    /// <param name="userId">The user's id.</param>
    /// <returns>The user's favorite rows.</returns>
    Task<ICollection<UserFavorite>> ReadAllAsync(string userId);

    /// <summary>
    /// Checks whether a user has saved a recipe.
    /// </summary>
    /// <param name="userId">The user's id.</param>
    /// <param name="recipeId">The recipe's id.</param>
    /// <returns>True if it is saved.</returns>
    Task<bool> ExistsAsync(string userId, int recipeId);

    /// <summary>
    /// Removes a saved recipe for a user. Does nothing if it wasn't saved.
    /// </summary>
    /// <param name="userId">The user's id.</param>
    /// <param name="recipeId">The recipe's id.</param>
    Task DeleteAsync(string userId, int recipeId);

    /// <summary>
    /// Saves the recipe if it isn't saved yet, or removes it if it is.
    /// </summary>
    /// <param name="userId">The user's id.</param>
    /// <param name="recipeId">The recipe's id.</param>
    /// <returns>True if the recipe is saved after the toggle, false if it was removed.</returns>
    Task<bool> ToggleAsync(string userId, int recipeId);
}
