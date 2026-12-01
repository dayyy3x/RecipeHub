using Microsoft.EntityFrameworkCore;
using RecipeHub.Data;
using RecipeHub.Models;

namespace RecipeHub.Services;

/// <summary>
/// Entity Framework Core version of <see cref="IFavoriteRepository"/>.
/// </summary>
public class DbFavoriteRepository : IFavoriteRepository
{
    private readonly ApplicationDbContext _db;

    /// <summary>
    /// Creates the repository.
    /// </summary>
    /// <param name="db">The database context, supplied by dependency injection.</param>
    public DbFavoriteRepository(ApplicationDbContext db)
    {
        _db = db;
    }

    /// <inheritdoc />
    public async Task<UserFavorite> CreateAsync(string userId, int recipeId)
    {
        var existing = await _db.UserFavorites.FindAsync(userId, recipeId);
        if (existing != null)
        {
            return existing; // already saved, so saving again changes nothing
        }
        var favorite = new UserFavorite { UserId = userId, RecipeId = recipeId, SavedDate = DateTime.Now };
        await _db.UserFavorites.AddAsync(favorite);
        await _db.SaveChangesAsync();
        return favorite;
    }

    /// <inheritdoc />
    public async Task<ICollection<UserFavorite>> ReadAllAsync(string userId)
    {
        return await _db.UserFavorites
            .Include(f => f.Recipe)
            .Where(f => f.UserId == userId)
            .OrderByDescending(f => f.SavedDate)
            .ToListAsync();
    }

    /// <inheritdoc />
    public async Task<bool> ExistsAsync(string userId, int recipeId)
    {
        return await _db.UserFavorites.AnyAsync(f => f.UserId == userId && f.RecipeId == recipeId);
    }

    /// <inheritdoc />
    public async Task DeleteAsync(string userId, int recipeId)
    {
        var favorite = await _db.UserFavorites.FindAsync(userId, recipeId);
        if (favorite != null)
        {
            _db.UserFavorites.Remove(favorite);
            await _db.SaveChangesAsync();
        }
    }

    /// <inheritdoc />
    public async Task<bool> ToggleAsync(string userId, int recipeId)
    {
        if (await ExistsAsync(userId, recipeId))
        {
            await DeleteAsync(userId, recipeId);
            return false;
        }
        await CreateAsync(userId, recipeId);
        return true;
    }
}
