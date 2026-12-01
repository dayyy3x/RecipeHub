using Microsoft.EntityFrameworkCore;
using RecipeHub.Data;
using RecipeHub.Models;

namespace RecipeHub.Services;

/// <summary>
/// Entity Framework Core version of <see cref="IRecipeRepository"/>.
/// </summary>
public class DbRecipeRepository : IRecipeRepository
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Creates the repository.
    /// </summary>
    /// <param name="db">The database context, supplied by dependency injection.</param>
    public DbRecipeRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// Starts a query that loads everything a recipe page or card needs.
    /// </summary>
    /// <returns>A recipe query with author, ingredients and categories included.</returns>
    private IQueryable<Recipe> Full()
    {
        return _db.Recipes
            .Include(r => r.User)
            .Include(r => r.RecipeIngredients).ThenInclude(ri => ri.Ingredient)
            .Include(r => r.RecipeCategories).ThenInclude(rc => rc.Category);
    }

    /// <inheritdoc />
    public async Task<Recipe> CreateAsync(Recipe recipe)
    {
        recipe.CreatedDate = DateTime.Now;
        await _db.Recipes.AddAsync(recipe);
        // One SaveChanges call writes the recipe and all its link rows together.
        await _db.SaveChangesAsync();
        return recipe;
    }

    /// <inheritdoc />
    public async Task<Recipe?> ReadAsync(int id)
    {
        return await Full().FirstOrDefaultAsync(r => r.RecipeId == id);
    }

    /// <inheritdoc />
    public async Task<ICollection<Recipe>> ReadAllAsync()
    {
        return await Full().OrderByDescending(r => r.CreatedDate).ToListAsync();
    }

    /// <inheritdoc />
    public async Task UpdateAsync(int oldId, Recipe recipe)
    {
        var existing = await _db.Recipes
            .Include(r => r.RecipeIngredients)
            .Include(r => r.RecipeCategories)
            .FirstOrDefaultAsync(r => r.RecipeId == oldId);
        if (existing == null)
        {
            return;
        }

        existing.Title = recipe.Title;
        existing.Description = recipe.Description;
        existing.Instructions = recipe.Instructions;
        existing.PrepTime = recipe.PrepTime;
        existing.CookTime = recipe.CookTime;
        existing.Servings = recipe.Servings;
        existing.ImageUrl = recipe.ImageUrl;

        // Simplest correct way to edit a many-to-many list: remove the old link rows
        // and add the new ones. Rows the user removed on the form are gone after this.
        _db.RecipeIngredients.RemoveRange(existing.RecipeIngredients);
        _db.RecipeCategories.RemoveRange(existing.RecipeCategories);
        foreach (var ri in recipe.RecipeIngredients)
        {
            existing.RecipeIngredients.Add(new RecipeIngredient
            {
                IngredientId = ri.IngredientId,
                Quantity = ri.Quantity,
                Notes = ri.Notes
            });
        }
        foreach (var rc in recipe.RecipeCategories)
        {
            existing.RecipeCategories.Add(new RecipeCategory { CategoryId = rc.CategoryId });
        }

        await _db.SaveChangesAsync();
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        var recipe = await _db.Recipes.FindAsync(id);
        if (recipe != null)
        {
            // Cascade delete (set up in ApplicationDbContext) removes the link rows.
            _db.Recipes.Remove(recipe);
            await _db.SaveChangesAsync();
        }
    }

    /// <inheritdoc />
    public async Task<ICollection<Recipe>> ReadByAuthorAsync(string userId)
    {
        return await Full()
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedDate)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<ICollection<Recipe>> ReadFavoritesAsync(string userId)
    {
        return await Full()
            .Where(r => r.Favorites.Any(f => f.UserId == userId))
            .OrderByDescending(r => r.Favorites.Where(f => f.UserId == userId).Max(f => f.SavedDate))
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<HashSet<int>> ReadFavoriteIdsAsync(string? userId)
    {
        if (string.IsNullOrEmpty(userId))
        {
            return new HashSet<int>();
        }
        var ids = await _db.UserFavorites
            .Where(f => f.UserId == userId)
            .Select(f => f.RecipeId)
            .ToListAsync();
        return ids.ToHashSet();
    }
}
