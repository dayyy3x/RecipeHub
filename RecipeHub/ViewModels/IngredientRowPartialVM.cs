using RecipeHub.Models;

namespace RecipeHub.ViewModels;

/// <summary>
/// What the _IngredientRow partial needs to draw one row of the recipe form.
/// </summary>
public class IngredientRowPartialVM
{
    /// <summary>
    /// The row's position in the list as text. It is "__index__" in the hidden
    /// template that recipe-form.js copies when the user adds a row.
    /// </summary>
    public string Index { get; set; } = "0";

    /// <summary>The row's current values.</summary>
    public IngredientRowVM Row { get; set; } = new();

    /// <summary>Every ingredient, for the dropdown.</summary>
    public ICollection<Ingredient> AllIngredients { get; set; } = new List<Ingredient>();
}
