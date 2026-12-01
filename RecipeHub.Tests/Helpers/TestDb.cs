using Microsoft.EntityFrameworkCore;
using RecipeHub.Data;
using RecipeHub.Models;

namespace RecipeHub.Tests.Helpers;

/// <summary>
/// Builds a fresh in-memory database for unit tests, with a small known set of data.
/// Each call gets its own database, so tests never affect each other.
/// </summary>
public static class TestDb
{
    /// <summary>
    /// Creates an empty in-memory ApplicationDbContext.
    /// </summary>
    /// <returns>A new context backed by its own in-memory database.</returns>
    public static ApplicationDbContext Create()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase("RecipeHubTest_" + Guid.NewGuid())
            .Options;
        return new ApplicationDbContext(options);
    }

    /// <summary>
    /// Adds two users, two categories, three ingredients and two recipes.
    /// </summary>
    /// <param name="db">The context to fill.</param>
    /// <returns>The objects that were added, so tests can use their ids.</returns>
    public static async Task<Seeded> SeedAsync(ApplicationDbContext db)
    {
        var maya = new ApplicationUser { Id = "maya", UserName = "maya@test", Email = "maya@test", DisplayName = "Maya Chen" };
        var alex = new ApplicationUser { Id = "alex", UserName = "alex@test", Email = "alex@test", DisplayName = "Alex Rivera" };
        db.Users.AddRange(maya, alex);

        var dinner = new Category { Name = "Dinner" };
        var lunch = new Category { Name = "Lunch" };
        db.Categories.AddRange(dinner, lunch);

        var pasta = new Ingredient { Name = "Pasta", Unit = "g" };
        var basil = new Ingredient { Name = "Basil", Unit = "cups" };
        var salt = new Ingredient { Name = "Salt", Unit = "pinch" };
        db.Ingredients.AddRange(pasta, basil, salt);
        await db.SaveChangesAsync();

        var pesto = new Recipe
        {
            Title = "Pesto pasta", Description = "Green and good.", Instructions = "Cook: Boil it.",
            PrepTime = 10, CookTime = 15, Servings = 4, UserId = maya.Id, CreatedDate = DateTime.Now.AddDays(-2)
        };
        pesto.RecipeIngredients.Add(new RecipeIngredient { IngredientId = pasta.IngredientId, Quantity = 300 });
        pesto.RecipeIngredients.Add(new RecipeIngredient { IngredientId = basil.IngredientId, Quantity = 2, Notes = "fresh" });
        pesto.RecipeCategories.Add(new RecipeCategory { CategoryId = dinner.CategoryId });

        var salad = new Recipe
        {
            Title = "Green salad", Description = "Crunchy.", Instructions = "Toss: Mix it.",
            PrepTime = 5, CookTime = 0, Servings = 2, UserId = alex.Id, CreatedDate = DateTime.Now.AddDays(-1)
        };
        salad.RecipeIngredients.Add(new RecipeIngredient { IngredientId = salt.IngredientId, Quantity = 1 });
        salad.RecipeCategories.Add(new RecipeCategory { CategoryId = lunch.CategoryId });

        db.Recipes.AddRange(pesto, salad);
        await db.SaveChangesAsync();

        return new Seeded(maya, alex, dinner, lunch, pasta, basil, salt, pesto, salad);
    }

    /// <summary>The rows <see cref="SeedAsync"/> added.</summary>
    public record Seeded(ApplicationUser Maya, ApplicationUser Alex, Category Dinner, Category Lunch,
        Ingredient Pasta, Ingredient Basil, Ingredient Salt, Recipe Pesto, Recipe Salad);
}
