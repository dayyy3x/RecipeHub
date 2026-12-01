using System.ComponentModel.DataAnnotations;

namespace RecipeHub.Models;

/// <summary>
/// A recipe shared by a user. Recipe is the center of the data model: it links to
/// ingredients, categories and the users who saved it.
/// </summary>
public class Recipe
{
    /// <summary>Primary key.</summary>
    public int RecipeId { get; set; }

    /// <summary>The recipe name, for example "Basil pesto pasta".</summary>
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;

    /// <summary>A short description shown under the title.</summary>
    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// The steps, one per line. A line can start with a short name and a colon,
    /// for example "Make the pesto: Blend the basil...", to give the step a heading.
    /// </summary>
    [Required, StringLength(4000)]
    public string Instructions { get; set; } = string.Empty;

    /// <summary>Preparation time in minutes.</summary>
    [Range(0, 600)]
    [Display(Name = "Prep time (min)")]
    public int PrepTime { get; set; }

    /// <summary>Cooking time in minutes.</summary>
    [Range(0, 600)]
    [Display(Name = "Cook time (min)")]
    public int CookTime { get; set; }

    /// <summary>How many people the recipe serves.</summary>
    [Range(1, 50)]
    public int Servings { get; set; }

    /// <summary>Optional link to a photo of the dish.</summary>
    [StringLength(300)]
    [Display(Name = "Recipe photo URL")]
    public string? ImageUrl { get; set; }

    /// <summary>When the recipe was first saved.</summary>
    public DateTime CreatedDate { get; set; } = DateTime.Now;

    /// <summary>Foreign key to the author.</summary>
    [Required]
    public string UserId { get; set; } = string.Empty;

    /// <summary>The user who wrote the recipe.</summary>
    public ApplicationUser? User { get; set; }

    /// <summary>The ingredients in this recipe, with amounts (many-to-many through RecipeIngredient).</summary>
    public ICollection<RecipeIngredient> RecipeIngredients { get; set; } = new List<RecipeIngredient>();

    /// <summary>The categories this recipe belongs to (many-to-many through RecipeCategory).</summary>
    public ICollection<RecipeCategory> RecipeCategories { get; set; } = new List<RecipeCategory>();

    /// <summary>The users who saved this recipe (many-to-many through UserFavorite).</summary>
    public ICollection<UserFavorite> Favorites { get; set; } = new List<UserFavorite>();

    /// <summary>Total time in minutes, used on recipe cards.</summary>
    public int TotalTime => PrepTime + CookTime;
}
