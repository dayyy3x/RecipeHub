using Microsoft.EntityFrameworkCore;
using RecipeHub.Models;
using RecipeHub.Services;
using RecipeHub.Tests.Helpers;

namespace RecipeHub.Tests.Unit;

/// <summary>
/// Tests for DbRecipeRepository: create, read, update and delete, plus the
/// author and favorites queries. Each test uses its own in-memory database.
/// </summary>
public class RecipeRepositoryTests
{
    /// <summary>Creating a recipe saves its ingredient and category links in the same call.</summary>
    [Fact]
    public async Task CreateAsync_SavesRecipeWithItsLinks()
    {
        using var db = TestDb.Create();
        var s = await TestDb.SeedAsync(db);
        var repo = new DbRecipeRepository(db);

        var recipe = new Recipe { Title = "Toast", Description = "d", Instructions = "i", Servings = 1, UserId = s.Maya.Id };
        recipe.RecipeIngredients.Add(new RecipeIngredient { IngredientId = s.Salt.IngredientId, Quantity = 1 });
        recipe.RecipeCategories.Add(new RecipeCategory { CategoryId = s.Lunch.CategoryId });
        var saved = await repo.CreateAsync(recipe);

        var loaded = await repo.ReadAsync(saved.RecipeId);
        Assert.NotNull(loaded);
        Assert.Single(loaded!.RecipeIngredients);
        Assert.Equal("Salt", loaded.RecipeIngredients.First().Ingredient!.Name);
        Assert.Equal("Lunch", loaded.RecipeCategories.First().Category!.Name);
    }

    /// <summary>Reading an id that doesn't exist returns null instead of throwing.</summary>
    [Fact]
    public async Task ReadAsync_UnknownId_ReturnsNull()
    {
        using var db = TestDb.Create();
        await TestDb.SeedAsync(db);
        Assert.Null(await new DbRecipeRepository(db).ReadAsync(12345));
    }

    /// <summary>ReadAll returns every recipe with the newest first.</summary>
    [Fact]
    public async Task ReadAllAsync_ReturnsNewestFirst()
    {
        using var db = TestDb.Create();
        await TestDb.SeedAsync(db);
        var all = await new DbRecipeRepository(db).ReadAllAsync();
        Assert.Equal(new[] { "Green salad", "Pesto pasta" }, all.Select(r => r.Title));
    }

    /// <summary>Updating replaces the fields and the whole ingredient list (removed rows are gone).</summary>
    [Fact]
    public async Task UpdateAsync_ReplacesFieldsAndIngredientRows()
    {
        using var db = TestDb.Create();
        var s = await TestDb.SeedAsync(db);
        var repo = new DbRecipeRepository(db);

        var changes = new Recipe { Title = "Better pesto", Description = "New", Instructions = "i", Servings = 6, UserId = s.Maya.Id };
        changes.RecipeIngredients.Add(new RecipeIngredient { IngredientId = s.Salt.IngredientId, Quantity = 2 });
        changes.RecipeCategories.Add(new RecipeCategory { CategoryId = s.Lunch.CategoryId });
        await repo.UpdateAsync(s.Pesto.RecipeId, changes);

        var loaded = await repo.ReadAsync(s.Pesto.RecipeId);
        Assert.Equal("Better pesto", loaded!.Title);
        Assert.Equal(6, loaded.Servings);
        Assert.Equal(new[] { "Salt" }, loaded.RecipeIngredients.Select(ri => ri.Ingredient!.Name));
        Assert.Equal(new[] { "Lunch" }, loaded.RecipeCategories.Select(rc => rc.Category!.Name));
    }

    /// <summary>Deleting a recipe removes it.</summary>
    [Fact]
    public async Task DeleteAsync_RemovesRecipe()
    {
        using var db = TestDb.Create();
        var s = await TestDb.SeedAsync(db);
        var repo = new DbRecipeRepository(db);

        await repo.DeleteAsync(s.Salad.RecipeId);

        Assert.Null(await repo.ReadAsync(s.Salad.RecipeId));
        Assert.Equal(1, await db.Recipes.CountAsync());
    }

    /// <summary>ReadByAuthor only returns that user's recipes.</summary>
    [Fact]
    public async Task ReadByAuthorAsync_OnlyReturnsThatAuthorsRecipes()
    {
        using var db = TestDb.Create();
        var s = await TestDb.SeedAsync(db);
        var mine = await new DbRecipeRepository(db).ReadByAuthorAsync(s.Maya.Id);
        Assert.Equal(new[] { "Pesto pasta" }, mine.Select(r => r.Title));
    }

    /// <summary>Favorites come back most recently saved first, and the id set matches.</summary>
    [Fact]
    public async Task Favorites_AreReturnedNewestSavedFirst()
    {
        using var db = TestDb.Create();
        var s = await TestDb.SeedAsync(db);
        db.UserFavorites.AddRange(
            new UserFavorite { UserId = s.Maya.Id, RecipeId = s.Pesto.RecipeId, SavedDate = DateTime.Now.AddHours(-5) },
            new UserFavorite { UserId = s.Maya.Id, RecipeId = s.Salad.RecipeId, SavedDate = DateTime.Now });
        await db.SaveChangesAsync();
        var repo = new DbRecipeRepository(db);

        var favorites = await repo.ReadFavoritesAsync(s.Maya.Id);
        var ids = await repo.ReadFavoriteIdsAsync(s.Maya.Id);

        Assert.Equal(new[] { "Green salad", "Pesto pasta" }, favorites.Select(r => r.Title));
        Assert.Equal(new HashSet<int> { s.Pesto.RecipeId, s.Salad.RecipeId }, ids);
    }

    /// <summary>A visitor (no user id) has no favorites.</summary>
    [Fact]
    public async Task ReadFavoriteIdsAsync_Visitor_IsEmpty()
    {
        using var db = TestDb.Create();
        await TestDb.SeedAsync(db);
        Assert.Empty(await new DbRecipeRepository(db).ReadFavoriteIdsAsync(null));
    }
}
