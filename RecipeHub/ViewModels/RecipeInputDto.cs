using System.ComponentModel.DataAnnotations;

namespace RecipeHub.ViewModels;

/// <summary>
/// The JSON body the Recipes API accepts for POST and PUT.
/// </summary>
public class RecipeInputDto
{
    /// <summary>The recipe name.</summary>
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    /// <summary>A short description.</summary>
    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    /// <summary>The steps, one per line.</summary>
    [Required, StringLength(4000)]
    public string Instructions { get; set; } = string.Empty;

    /// <summary>Optional photo link.</summary>
    [StringLength(300)]
    public string? ImageUrl { get; set; }

    /// <summary>Preparation time in minutes.</summary>
    [Range(0, 600)]
    public int PrepTime { get; set; }

    /// <summary>Cooking time in minutes.</summary>
    [Range(0, 600)]
    public int CookTime { get; set; }

    /// <summary>How many people it serves.</summary>
    [Range(1, 50)]
    public int Servings { get; set; }

    /// <summary>The category ids the recipe belongs to.</summary>
    public List<int> CategoryIds { get; set; } = new();

    /// <summary>The ingredient rows.</summary>
    [MinLength(1, ErrorMessage = "A recipe needs at least one ingredient.")]
    public List<IngredientRowVM> Ingredients { get; set; } = new();
}
