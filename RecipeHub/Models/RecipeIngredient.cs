using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RecipeHub.Models;

/// <summary>
/// Join entity between Recipe and Ingredient. It also stores how much of the
/// ingredient the recipe needs, so "2 cups of flour" belongs to the link, not to flour.
/// </summary>
public class RecipeIngredient
{
    /// <summary>Part of the composite key: the recipe.</summary>
    public int RecipeId { get; set; }

    /// <summary>The recipe this row belongs to.</summary>
    public Recipe? Recipe { get; set; }

    /// <summary>Part of the composite key: the ingredient.</summary>
    public int IngredientId { get; set; }

    /// <summary>The ingredient used.</summary>
    public Ingredient? Ingredient { get; set; }

    /// <summary>How much of the ingredient, in the ingredient's unit.</summary>
    [Range(0.01, 10000)]
    [Column(TypeName = "decimal(8,2)")]
    public decimal Quantity { get; set; }

    /// <summary>Optional notes such as "chopped" or "to taste".</summary>
    [StringLength(100)]
    public string? Notes { get; set; }
}
