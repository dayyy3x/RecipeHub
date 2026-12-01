using Microsoft.EntityFrameworkCore;
using RecipeHub.Data;
using RecipeHub.Models;

namespace RecipeHub.Services;

/// <summary>
/// Entity Framework Core version of <see cref="IRecipeSearchService"/>. The filters are
/// added to one query, so SQL Server does the matching across Recipe, Category and Ingredient.
/// </summary>
public class DbRecipeSearchService : IRecipeSearchService
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Creates the service.
    /// </summary>
    /// <param name="db">The database context, supplied by dependency injection.</param>
    public DbRecipeSearchService(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<ICollection<Recipe>> SearchAsync(string? term, int? categoryId, int? ingredientId)
    {
        IQueryable<Recipe> query = _db.Recipes
            .Include(r => r.User)
            .Include(r => r.RecipeCategories).ThenInclude(rc => rc.Category)
            .Include(r => r.RecipeIngredients).ThenInclude(ri => ri.Ingredient);

        if (!string.IsNullOrWhiteSpace(term))
        {
            var t = term.Trim();
            // Matches the recipe's own text or the name of any ingredient in it.
            query = query.Where(r => r.Title.Contains(t)
                                  || r.Description.Contains(t)
                                  || r.RecipeIngredients.Any(ri => ri.Ingredient!.Name.Contains(t)));
        }
        if (categoryId is > 0)
        {
            query = query.Where(r => r.RecipeCategories.Any(rc => rc.CategoryId == categoryId));
        }
        if (ingredientId is > 0)
        {
            query = query.Where(r => r.RecipeIngredients.Any(ri => ri.IngredientId == ingredientId));
        }

        return await query.OrderByDescending(r => r.CreatedDate).ToListAsync();
    }
}
