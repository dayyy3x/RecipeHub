using System.ComponentModel.DataAnnotations;
using RecipeHub.Models;
using RecipeHub.ViewModels;

namespace RecipeHub.Tests.Unit;

/// <summary>
/// Tests for the recipe form view model (copying to and from a Recipe and its
/// validation rules) and the user initials helper.
/// </summary>
public class ModelAndViewModelTests
{
    /// <summary>
    /// Runs the data annotation checks the same way MVC does.
    /// </summary>
    /// <param name="model">The object to check.</param>
    /// <returns>The names of the properties that failed.</returns>
    private static List<string> Invalid(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results.SelectMany(r => r.MemberNames).ToList();
    }

    /// <summary>A valid form with nothing wrong.</summary>
    private static RecipeFormVM ValidForm() => new()
    {
        Title = "  Pancakes ", Description = " Fluffy ", Instructions = " Mix: Stir. ",
        PrepTime = 5, CookTime = 10, Servings = 2, CategoryIds = new() { 1, 1, 2 },
        Ingredients = new() { new IngredientRowVM { IngredientId = 3, Quantity = 1.5m, Notes = "  sifted " } }
    };

    /// <summary>ToRecipe trims text, drops duplicate categories and copies the rows.</summary>
    [Fact]
    public void ToRecipe_TrimsTextAndDropsDuplicateCategories()
    {
        var recipe = ValidForm().ToRecipe("user-1");

        Assert.Equal("Pancakes", recipe.Title);
        Assert.Equal("Fluffy", recipe.Description);
        Assert.Equal("user-1", recipe.UserId);
        Assert.Null(recipe.ImageUrl);
        Assert.Equal(new[] { 1, 2 }, recipe.RecipeCategories.Select(rc => rc.CategoryId));
        var row = Assert.Single(recipe.RecipeIngredients);
        Assert.Equal(1.5m, row.Quantity);
        Assert.Equal("sifted", row.Notes);
    }

    /// <summary>FromRecipe then ToRecipe gives back the same values (used by the edit page).</summary>
    [Fact]
    public void FromRecipe_RoundTrips()
    {
        var original = ValidForm().ToRecipe("u");
        original.RecipeId = 7;
        original.ImageUrl = "/images/food/pasta.jpg";

        var vm = RecipeFormVM.FromRecipe(original);

        Assert.Equal(7, vm.RecipeId);
        Assert.Equal("Pancakes", vm.Title);
        Assert.Equal("/images/food/pasta.jpg", vm.ImageUrl);
        Assert.Equal(new[] { 1, 2 }, vm.CategoryIds);
        Assert.Equal(3, Assert.Single(vm.Ingredients).IngredientId);
    }

    /// <summary>A complete form passes validation.</summary>
    [Fact]
    public void ValidForm_HasNoErrors()
    {
        Assert.Empty(Invalid(ValidForm()));
    }

    /// <summary>Missing title and out-of-range numbers are caught.</summary>
    [Fact]
    public void Form_RequiredAndRangeRules()
    {
        var vm = ValidForm();
        vm.Title = "";
        vm.Servings = 0;
        vm.PrepTime = 601;

        var errors = Invalid(vm);

        Assert.Contains(nameof(RecipeFormVM.Title), errors);
        Assert.Contains(nameof(RecipeFormVM.Servings), errors);
        Assert.Contains(nameof(RecipeFormVM.PrepTime), errors);
    }

    /// <summary>The photo link accepts web addresses and paths on this site, and nothing else.</summary>
    [Theory]
    [InlineData("https://example.com/dish.jpg", true)]
    [InlineData("http://example.com/dish.png", true)]
    [InlineData("/images/food/pasta.jpg", true)]
    [InlineData("/uploads/recipes/abc.jpg", true)]
    [InlineData("pasta.jpg", false)]
    [InlineData("ftp://example.com/dish.jpg", false)]
    [InlineData("javascript:alert(1)", false)]
    public void ImageUrl_AcceptsWebLinksAndSitePathsOnly(string url, bool valid)
    {
        var vm = ValidForm();
        vm.ImageUrl = url;
        Assert.Equal(valid, !Invalid(vm).Contains(nameof(RecipeFormVM.ImageUrl)));
    }

    /// <summary>An ingredient row needs a real ingredient and an amount above zero.</summary>
    [Fact]
    public void IngredientRow_NeedsIngredientAndPositiveAmount()
    {
        var errors = Invalid(new IngredientRowVM { IngredientId = 0, Quantity = 0 });
        Assert.Contains(nameof(IngredientRowVM.IngredientId), errors);
        Assert.Contains(nameof(IngredientRowVM.Quantity), errors);
    }

    /// <summary>Initials come from the first and last words of the display name.</summary>
    [Theory]
    [InlineData("Maya Chen", "MC")]
    [InlineData("jordan", "J")]
    [InlineData("Ana Maria Lopez", "AL")]
    [InlineData("", "?")]
    [InlineData(null, "?")]
    public void MakeInitials(string? name, string expected)
    {
        Assert.Equal(expected, ApplicationUser.MakeInitials(name));
    }
}
