using Microsoft.EntityFrameworkCore;
using RecipeHub.Data;
using RecipeHub.Models;

namespace RecipeHub.Services;

/// <summary>
/// Entity Framework Core version of <see cref="IIngredientRepository"/>.
/// </summary>
public class DbIngredientRepository : IIngredientRepository
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Creates the repository.
    /// </summary>
    /// <param name="db">The database context, supplied by dependency injection.</param>
    public DbIngredientRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<Ingredient> CreateAsync(Ingredient ingredient)
    {
        await _db.Ingredients.AddAsync(ingredient);
        await _db.SaveChangesAsync();
        return ingredient;
    }

    /// <inheritdoc />
    public async Task<Ingredient?> ReadAsync(int id)
    {
        return await _db.Ingredients
            .Include(i => i.RecipeIngredients)
            .FirstOrDefaultAsync(i => i.IngredientId == id);
    }

    /// <inheritdoc />
    public async Task<ICollection<Ingredient>> ReadAllAsync()
    {
        return await _db.Ingredients
            .Include(i => i.RecipeIngredients)
            .OrderBy(i => i.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task UpdateAsync(int oldId, Ingredient ingredient)
    {
        var existing = await _db.Ingredients.FindAsync(oldId);
        if (existing != null)
        {
            existing.Name = ingredient.Name;
            existing.Unit = ingredient.Unit;
            await _db.SaveChangesAsync();
        }
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        var ingredient = await _db.Ingredients.FindAsync(id);
        if (ingredient != null)
        {
            _db.Ingredients.Remove(ingredient);
            await _db.SaveChangesAsync();
        }
    }

    /// <inheritdoc />
    public async Task<bool> IsInUseAsync(int id)
    {
        return await _db.RecipeIngredients.AnyAsync(ri => ri.IngredientId == id);
    }

    /// <inheritdoc />
    public async Task<bool> NameExistsAsync(string name, int exceptId = 0)
    {
        var trimmed = name.Trim().ToLower();
        return await _db.Ingredients.AnyAsync(i => i.Name.ToLower() == trimmed && i.IngredientId != exceptId);
    }
}
