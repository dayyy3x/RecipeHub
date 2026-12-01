using RecipeHub.Models;
using RecipeHub.Services;
using RecipeHub.Tests.Helpers;

namespace RecipeHub.Tests.Unit;

/// <summary>
/// Tests for the ingredient and category repositories: create, update, delete,
/// the "in use" check and the duplicate-name check.
/// </summary>
public class CatalogRepositoryTests
{
    /// <summary>Ingredients come back in alphabetical order.</summary>
    [Fact]
    public async Task Ingredients_ReadAll_IsAlphabetical()
    {
        using var db = TestDb.Create();
        await TestDb.SeedAsync(db);
        var names = (await new DbIngredientRepository(db).ReadAllAsync()).Select(i => i.Name);
        Assert.Equal(new[] { "Basil", "Pasta", "Salt" }, names);
    }

    /// <summary>Name checks ignore case and can skip the item being renamed.</summary>
    [Fact]
    public async Task Ingredients_NameExists_IgnoresCaseAndCanSkipAnId()
    {
        using var db = TestDb.Create();
        var s = await TestDb.SeedAsync(db);
        var repo = new DbIngredientRepository(db);

        Assert.True(await repo.NameExistsAsync("basil"));
        Assert.True(await repo.NameExistsAsync("  BASIL "));
        Assert.False(await repo.NameExistsAsync("Basil", exceptId: s.Basil.IngredientId));
        Assert.False(await repo.NameExistsAsync("Lemon zest"));
    }

    /// <summary>An ingredient a recipe uses is "in use"; an unused one isn't.</summary>
    [Fact]
    public async Task Ingredients_IsInUse()
    {
        using var db = TestDb.Create();
        var s = await TestDb.SeedAsync(db);
        var repo = new DbIngredientRepository(db);
        var unused = await repo.CreateAsync(new Ingredient { Name = "Saffron", Unit = "pinch" });

        Assert.True(await repo.IsInUseAsync(s.Basil.IngredientId));
        Assert.False(await repo.IsInUseAsync(unused.IngredientId));
    }

    /// <summary>Update changes the name and unit; delete removes the row.</summary>
    [Fact]
    public async Task Ingredients_UpdateAndDelete()
    {
        using var db = TestDb.Create();
        await TestDb.SeedAsync(db);
        var repo = new DbIngredientRepository(db);
        var saffron = await repo.CreateAsync(new Ingredient { Name = "Saffron", Unit = "pinch" });

        await repo.UpdateAsync(saffron.IngredientId, new Ingredient { Name = "Saffron threads", Unit = "g" });
        var updated = await repo.ReadAsync(saffron.IngredientId);
        Assert.Equal("Saffron threads", updated!.Name);
        Assert.Equal("g", updated.Unit);

        await repo.DeleteAsync(saffron.IngredientId);
        Assert.Null(await repo.ReadAsync(saffron.IngredientId));
    }

    /// <summary>Categories: in-use check and case-insensitive duplicate names.</summary>
    [Fact]
    public async Task Categories_InUseAndNameExists()
    {
        using var db = TestDb.Create();
        var s = await TestDb.SeedAsync(db);
        var repo = new DbCategoryRepository(db);
        var dessert = await repo.CreateAsync(new Category { Name = "Dessert" });

        Assert.True(await repo.IsInUseAsync(s.Dinner.CategoryId));
        Assert.False(await repo.IsInUseAsync(dessert.CategoryId));
        Assert.True(await repo.NameExistsAsync("dinner"));
        Assert.False(await repo.NameExistsAsync("Dinner", exceptId: s.Dinner.CategoryId));
    }
}
