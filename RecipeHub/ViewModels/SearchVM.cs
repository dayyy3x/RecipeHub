using RecipeHub.Models;

namespace RecipeHub.ViewModels;

/// <summary>
/// The search form's current filters, the lists to pick from, and the results.
/// </summary>
public class SearchVM
{
    /// <summary>The text typed in the search box.</summary>
    public string? Term { get; set; }

    /// <summary>The chosen category (0 for all).</summary>
    public int CategoryId { get; set; }

    /// <summary>The chosen ingredient (0 for any).</summary>
    public int IngredientId { get; set; }

    /// <summary>Every category, for the chips and the dropdown.</summary>
    public ICollection<Category> Categories { get; set; } = new List<Category>();

    /// <summary>Every ingredient, for the dropdown.</summary>
    public ICollection<Ingredient> Ingredients { get; set; } = new List<Ingredient>();

    /// <summary>The matching recipes.</summary>
    public ICollection<Recipe> Results { get; set; } = new List<Recipe>();

    /// <summary>True when at least one filter is set.</summary>
    public bool HasFilters => !string.IsNullOrWhiteSpace(Term) || CategoryId > 0 || IngredientId > 0;
}
