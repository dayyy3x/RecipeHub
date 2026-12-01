using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using RecipeHub.Models;
using System.ComponentModel.DataAnnotations;

namespace RecipeHub.ViewModels;

/// <summary>
/// Everything the create and edit recipe forms need: the recipe fields, the chosen
/// categories, the ingredient rows, and the lists to pick from.
/// </summary>
public class RecipeFormVM
{
    /// <summary>The recipe's id (0 when creating).</summary>
    public int RecipeId { get; set; }

    /// <summary>The recipe name.</summary>
    [Required(ErrorMessage = "Give your recipe a title.")]
    [StringLength(100)]
    [Display(Name = "Recipe title")]
    public string Title { get; set; } = string.Empty;

    /// <summary>A short description.</summary>
    [Required(ErrorMessage = "Tell us a little about this recipe.")]
    [StringLength(500)]
    public string Description { get; set; } = string.Empty;

    /// <summary>The steps, one per line.</summary>
    [Required(ErrorMessage = "Add at least one step.")]
    [StringLength(4000)]
    [Display(Name = "Step-by-step instructions")]
    public string Instructions { get; set; } = string.Empty;

    /// <summary>
    /// Optional photo link: a full web address, or a path on this site such as
    /// /images/food/pasta.jpg or an uploaded /uploads/recipes/... file.
    /// </summary>
    [StringLength(300)]
    [RegularExpression(@"^(https?://\S+|/\S+)$", ErrorMessage = "Enter a full link that starts with http:// or https://")]
    [Display(Name = "Or paste a photo link")]
    public string? ImageUrl { get; set; }

    /// <summary>An optional photo uploaded from the user's device. It replaces the link when both are given.</summary>
    [Display(Name = "Upload a photo (optional)")]
    public IFormFile? Photo { get; set; }

    /// <summary>On the edit form: true when the user wants to take the current photo off the recipe.</summary>
    [Display(Name = "Remove the current photo")]
    public bool RemovePhoto { get; set; }

    /// <summary>Preparation time in minutes.</summary>
    [Range(0, 600, ErrorMessage = "Use a time from 0 to 600 minutes.")]
    [Display(Name = "Prep time (min)")]
    public int PrepTime { get; set; }

    /// <summary>Cooking time in minutes.</summary>
    [Range(0, 600, ErrorMessage = "Use a time from 0 to 600 minutes.")]
    [Display(Name = "Cook time (min)")]
    public int CookTime { get; set; }

    /// <summary>How many people it serves.</summary>
    [Range(1, 50, ErrorMessage = "Servings must be from 1 to 50.")]
    public int Servings { get; set; } = 4;

    /// <summary>The ids of the categories ticked on the form.</summary>
    [Display(Name = "Categories")]
    public List<int> CategoryIds { get; set; } = new();

    /// <summary>The ingredient rows, bound by index (Ingredients[0].Quantity and so on).</summary>
    public List<IngredientRowVM> Ingredients { get; set; } = new();

    /// <summary>Every ingredient, for the row dropdowns. Not posted back.</summary>
    [BindNever, ValidateNever]
    public ICollection<Ingredient> AllIngredients { get; set; } = new List<Ingredient>();

    /// <summary>Every category, for the checkboxes. Not posted back.</summary>
    [BindNever, ValidateNever]
    public ICollection<Category> AllCategories { get; set; } = new List<Category>();

    /// <summary>
    /// Copies the form into a new Recipe entity, including its link rows.
    /// </summary>
    /// <param name="userId">The author's user id.</param>
    /// <returns>A Recipe ready to save.</returns>
    public Recipe ToRecipe(string userId)
    {
        var recipe = new Recipe
        {
            RecipeId = RecipeId,
            Title = Title.Trim(),
            Description = Description.Trim(),
            Instructions = Instructions.Trim(),
            ImageUrl = string.IsNullOrWhiteSpace(ImageUrl) ? null : ImageUrl.Trim(),
            PrepTime = PrepTime,
            CookTime = CookTime,
            Servings = Servings,
            UserId = userId
        };
        foreach (var row in Ingredients)
        {
            recipe.RecipeIngredients.Add(new RecipeIngredient
            {
                IngredientId = row.IngredientId,
                Quantity = row.Quantity,
                Notes = string.IsNullOrWhiteSpace(row.Notes) ? null : row.Notes.Trim()
            });
        }
        foreach (var categoryId in CategoryIds.Distinct())
        {
            recipe.RecipeCategories.Add(new RecipeCategory { CategoryId = categoryId });
        }
        return recipe;
    }

    /// <summary>
    /// Fills a form from an existing recipe, for the edit page.
    /// </summary>
    /// <param name="recipe">The recipe to edit, with its links loaded.</param>
    /// <returns>A form view model holding the recipe's values.</returns>
    public static RecipeFormVM FromRecipe(Recipe recipe)
    {
        return new RecipeFormVM
        {
            RecipeId = recipe.RecipeId,
            Title = recipe.Title,
            Description = recipe.Description,
            Instructions = recipe.Instructions,
            ImageUrl = recipe.ImageUrl,
            PrepTime = recipe.PrepTime,
            CookTime = recipe.CookTime,
            Servings = recipe.Servings,
            CategoryIds = recipe.RecipeCategories.Select(rc => rc.CategoryId).ToList(),
            Ingredients = recipe.RecipeIngredients.Select(ri => new IngredientRowVM
            {
                IngredientId = ri.IngredientId,
                Quantity = ri.Quantity,
                Notes = ri.Notes
            }).ToList()
        };
    }
}
