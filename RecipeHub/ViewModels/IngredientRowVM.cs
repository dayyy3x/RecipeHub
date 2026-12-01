using System.ComponentModel.DataAnnotations;

namespace RecipeHub.ViewModels;

/// <summary>
/// One ingredient row on the recipe form: which ingredient, how much, and any notes.
/// </summary>
public class IngredientRowVM
{
    /// <summary>The chosen ingredient's id.</summary>
    [Range(1, int.MaxValue, ErrorMessage = "Pick an ingredient.")]
    [Display(Name = "Ingredient")]
    public int IngredientId { get; set; }

    /// <summary>How much of the ingredient, in its default unit.</summary>
    [Range(0.01, 10000, ErrorMessage = "Enter an amount above 0.")]
    [Display(Name = "Qty")]
    public decimal Quantity { get; set; }

    /// <summary>Optional notes such as "chopped".</summary>
    [StringLength(100)]
    public string? Notes { get; set; }
}
