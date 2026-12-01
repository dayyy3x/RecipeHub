using System.ComponentModel.DataAnnotations;

namespace RecipeHub.Models;

/// <summary>
/// A shared category such as Breakfast or Dinner. Admins manage this list.
/// </summary>
public class Category
{
    /// <summary>Primary key.</summary>
    public int CategoryId { get; set; }

    /// <summary>The category name. Must be unique.</summary>
    [Required, StringLength(40)]
    public string Name { get; set; } = string.Empty;

    /// <summary>A short description of what belongs in this category.</summary>
    [StringLength(200)]
    public string? Description { get; set; }

    /// <summary>The recipes in this category.</summary>
    public ICollection<RecipeCategory> RecipeCategories { get; set; } = new List<RecipeCategory>();
}
