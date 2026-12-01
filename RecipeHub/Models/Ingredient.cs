using System.ComponentModel.DataAnnotations;

namespace RecipeHub.Models;

/// <summary>
/// A shared ingredient that users pick from on the recipe form. Admins manage this list.
/// </summary>
public class Ingredient
{
    /// <summary>Primary key.</summary>
    public int IngredientId { get; set; }

    /// <summary>The ingredient name. Must be unique.</summary>
    [Required, StringLength(60)]
    public string Name { get; set; } = string.Empty;

    /// <summary>The unit amounts are measured in, for example "g", "cups" or "tbsp".</summary>
    [Required, StringLength(20)]
    [Display(Name = "Default unit")]
    public string Unit { get; set; } = string.Empty;

    /// <summary>The recipes that use this ingredient.</summary>
    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();
}
