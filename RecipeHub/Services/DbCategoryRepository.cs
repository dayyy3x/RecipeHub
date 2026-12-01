using Microsoft.EntityFrameworkCore;
using RecipeHub.Data;
using RecipeHub.Models;

namespace RecipeHub.Services;

/// <summary>
/// Entity Framework Core version of <see cref="ICategoryRepository"/>.
/// </summary>
public class DbCategoryRepository : ICategoryRepository
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Creates the repository.
    /// </summary>
    /// <param name="db">The database context, supplied by dependency injection.</param>
    public DbCategoryRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<Category> CreateAsync(Category category)
    {
        await _db.Categories.AddAsync(category);
        await _db.SaveChangesAsync();
        return category;
    }

    /// <inheritdoc />
    public async Task<Category?> ReadAsync(int id)
    {
        return await _db.Categories
            .Include(c => c.RecipeCategories)
            .FirstOrDefaultAsync(c => c.CategoryId == id);
    }

    /// <inheritdoc />
    public async Task<ICollection<Category>> ReadAllAsync()
    {
        return await _db.Categories
            .Include(c => c.RecipeCategories)
            .OrderBy(c => c.Name)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task UpdateAsync(int oldId, Category category)
    {
        var existing = await _db.Categories.FindAsync(oldId);
        if (existing != null)
        {
            existing.Name = category.Name;
            existing.Description = category.Description;
            await _db.SaveChangesAsync();
        }
    }

    /// <inheritdoc />
    public async Task DeleteAsync(int id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category != null)
        {
            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
        }
    }

    /// <inheritdoc />
    public async Task<bool> IsInUseAsync(int id)
    {
        return await _db.RecipeCategories.AnyAsync(rc => rc.CategoryId == id);
    }

    /// <inheritdoc />
    public async Task<bool> NameExistsAsync(string name, int exceptId = 0)
    {
        var trimmed = name.Trim().ToLower();
        return await _db.Categories.AnyAsync(c => c.Name.ToLower() == trimmed && c.CategoryId != exceptId);
    }
}
