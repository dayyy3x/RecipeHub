using RecipeHub.Models;

namespace RecipeHub.Services;

/// <summary>
/// Data access for the shared ingredient list.
/// </summary>
public interface IIngredientRepository
{
    /// <summary>
    /// Adds a new ingredient.
    /// </summary>
    /// <param name="ingredient">The ingredient to add.</param>
    /// <returns>The saved ingredient with its new id.</returns>
    Task<Ingredient> CreateAsync(Ingredient ingredient);

    /// <summary>
    /// Reads one ingredient.
    /// </summary>
    /// <param name="id">The ingredient's id.</param>
    /// <returns>The ingredient, or null if it doesn't exist.</returns>
    Task<Ingredient?> ReadAsync(int id);

    /// <summary>
    /// Reads every ingredient in alphabetical order, with the recipes that use each one.
    /// </summary>
    /// <returns>All ingredients.</returns>
    Task<ICollection<Ingredient>> ReadAllAsync();

    /// <summary>
    /// Changes an ingredient's name and unit.
    /// </summary>
    /// <param name="oldId">The id of the ingredient to change.</param>
    /// <param name="ingredient">The new values.</param>
    Task UpdateAsync(int oldId, Ingredient ingredient);

    /// <summary>
    /// Deletes an ingredient. Call <see cref="IsInUseAsync"/> first; the database refuses
    /// to delete an ingredient a recipe still uses.
    /// </summary>
    /// <param name="id">The id of the ingredient to delete.</param>
    Task DeleteAsync(int id);

    /// <summary>
    /// Checks whether any recipe uses an ingredient.
    /// </summary>
    /// <param name="id">The ingredient's id.</param>
    /// <returns>True if at least one recipe uses it.</returns>
    Task<bool> IsInUseAsync(int id);

    /// <summary>
    /// Checks whether another ingredient already has this name (case-insensitive).
    /// </summary>
    /// <param name="name">The name to check.</param>
    /// <param name="exceptId">An id to ignore, used when renaming an existing ingredient.</param>
    /// <returns>True if the name is taken.</returns>
    Task<bool> NameExistsAsync(string name, int exceptId = 0);
}
