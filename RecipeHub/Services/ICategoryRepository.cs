using RecipeHub.Models;

namespace RecipeHub.Services;

/// <summary>
/// Data access for the shared category list.
/// </summary>
public interface ICategoryRepository
{
    /// <summary>
    /// Adds a new category.
    /// </summary>
    /// <param name="category">The category to add.</param>
    /// <returns>The saved category with its new id.</returns>
    Task<Category> CreateAsync(Category category);

    /// <summary>
    /// Reads one category.
    /// </summary>
    /// <param name="id">The category's id.</param>
    /// <returns>The category, or null if it doesn't exist.</returns>
    Task<Category?> ReadAsync(int id);

    /// <summary>
    /// Reads every category in alphabetical order, with the recipes in each one.
    /// </summary>
    /// <returns>All categories.</returns>
    Task<ICollection<Category>> ReadAllAsync();

    /// <summary>
    /// Changes a category's name and description.
    /// </summary>
    /// <param name="oldId">The id of the category to change.</param>
    /// <param name="category">The new values.</param>
    Task UpdateAsync(int oldId, Category category);

    /// <summary>
    /// Deletes a category. Call <see cref="IsInUseAsync"/> first; the database refuses
    /// to delete a category a recipe still uses.
    /// </summary>
    /// <param name="id">The id of the category to delete.</param>
    Task DeleteAsync(int id);

    /// <summary>
    /// Checks whether any recipe is in a category.
    /// </summary>
    /// <param name="id">The category's id.</param>
    /// <returns>True if at least one recipe is in it.</returns>
    Task<bool> IsInUseAsync(int id);

    /// <summary>
    /// Checks whether another category already has this name (case-insensitive).
    /// </summary>
    /// <param name="name">The name to check.</param>
    /// <param name="exceptId">An id to ignore, used when renaming an existing category.</param>
    /// <returns>True if the name is taken.</returns>
    Task<bool> NameExistsAsync(string name, int exceptId = 0);
}
