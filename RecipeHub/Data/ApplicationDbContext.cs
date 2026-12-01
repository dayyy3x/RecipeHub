using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using RecipeHub.Models;

namespace RecipeHub.Data;

/// <summary>
/// The Entity Framework Core database context for RecipeHub. It includes the
/// Identity tables (users, roles) plus the app's own tables.
/// </summary>
public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
{
    /// <summary>
    /// Creates the context with the options set up in Program.cs.
    /// </summary>
    /// <param name="options">The database provider and connection string.</param>
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    /// <summary>All recipes.</summary>
    public DbSet<Recipe> Recipes => Set<Recipe>();

    /// <summary>The shared ingredient list.</summary>
    public DbSet<Ingredient> Ingredients => Set<Ingredient>();

    /// <summary>The shared category list.</summary>
    public DbSet<Category> Categories => Set<Category>();

    /// <summary>Recipe-to-ingredient links with quantities.</summary>
    public DbSet<RecipeIngredient> RecipeIngredients => Set<RecipeIngredient>();

    /// <summary>Recipe-to-category links.</summary>
    public DbSet<RecipeCategory> RecipeCategories => Set<RecipeCategory>();

    /// <summary>User-to-recipe favorite links.</summary>
    public DbSet<UserFavorite> UserFavorites => Set<UserFavorite>();

    /// <summary>
    /// Configures composite keys, relationships, delete behavior and unique names.
    /// </summary>
    /// <param name="modelBuilder">The builder used to describe the model.</param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Identity needs its own configuration first.
        base.OnModelCreating(modelBuilder);

        // Composite key: one row per recipe + ingredient pair.
        modelBuilder.Entity<RecipeIngredient>()
            .HasKey(ri => new { ri.RecipeId, ri.IngredientId });

        // Composite key: one row per recipe + category pair.
        modelBuilder.Entity<RecipeCategory>()
            .HasKey(rc => new { rc.RecipeId, rc.CategoryId });

        // Composite key: a user can save a recipe only once.
        modelBuilder.Entity<UserFavorite>()
            .HasKey(uf => new { uf.UserId, uf.RecipeId });

        // Deleting a recipe removes its links. Deleting an ingredient or category is
        // blocked while a recipe still uses it (the admin pages check this first).
        modelBuilder.Entity<RecipeIngredient>()
            .HasOne(ri => ri.Recipe).WithMany(r => r.RecipeIngredients)
            .HasForeignKey(ri => ri.RecipeId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<RecipeIngredient>()
            .HasOne(ri => ri.Ingredient).WithMany(i => i.RecipeIngredients)
            .HasForeignKey(ri => ri.IngredientId).OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<RecipeCategory>()
            .HasOne(rc => rc.Recipe).WithMany(r => r.RecipeCategories)
            .HasForeignKey(rc => rc.RecipeId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<RecipeCategory>()
            .HasOne(rc => rc.Category).WithMany(c => c.RecipeCategories)
            .HasForeignKey(rc => rc.CategoryId).OnDelete(DeleteBehavior.Restrict);

        // A recipe's author can't be deleted while they still have recipes.
        modelBuilder.Entity<Recipe>()
            .HasOne(r => r.User).WithMany(u => u.Recipes)
            .HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Restrict);

        // Favorites go away with the recipe. NoAction on the user side avoids
        // SQL Server's "multiple cascade paths" error.
        modelBuilder.Entity<UserFavorite>()
            .HasOne(uf => uf.Recipe).WithMany(r => r.Favorites)
            .HasForeignKey(uf => uf.RecipeId).OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<UserFavorite>()
            .HasOne(uf => uf.User).WithMany(u => u.Favorites)
            .HasForeignKey(uf => uf.UserId).OnDelete(DeleteBehavior.NoAction);

        // Ingredient and category names must be unique.
        modelBuilder.Entity<Ingredient>().HasIndex(i => i.Name).IsUnique();
        modelBuilder.Entity<Category>().HasIndex(c => c.Name).IsUnique();
    }
}
