using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Models;
using RecipeHub.Services;
using RecipeHub.ViewModels;

namespace RecipeHub.Controllers;

/// <summary>
/// Search and filter recipes by name, category and ingredient (story flow F02, AJAX feature 2).
/// </summary>
public class SearchController : Controller
{
    private readonly IRecipeSearchService _search;
    private readonly IRecipeRepository _recipeRepo;
    private readonly ICategoryRepository _categoryRepo;
    private readonly IIngredientRepository _ingredientRepo;
    private readonly UserManager<ApplicationUser> _userManager;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="search">The recipe search service.</param>
    /// <param name="recipeRepo">Recipe data access, used for the user's saved recipe ids.</param>
    /// <param name="categoryRepo">Category data access, for the filter list.</param>
    /// <param name="ingredientRepo">Ingredient data access, for the filter list.</param>
    /// <param name="userManager">Identity's user manager, used to find the logged-in user.</param>
    public SearchController(IRecipeSearchService search, IRecipeRepository recipeRepo, ICategoryRepository categoryRepo,
        IIngredientRepository ingredientRepo, UserManager<ApplicationUser> userManager)
    {
        _search = search;
        _recipeRepo = recipeRepo;
        _categoryRepo = categoryRepo;
        _ingredientRepo = ingredientRepo;
        _userManager = userManager;
    }

    /// <summary>
    /// GET /recipe/search?term=&amp;category=&amp;ingredient= - finds matching recipes.
    /// search.js asks for just the results (a partial view) so the grid updates without a reload;
    /// a normal request (or no JavaScript) gets the full search page.
    /// </summary>
    /// <param name="term">Text to look for.</param>
    /// <param name="category">Category id filter (0 for all).</param>
    /// <param name="ingredient">Ingredient id filter (0 for any).</param>
    /// <returns>The results partial for AJAX requests, otherwise the full search page.</returns>
    [HttpGet("/recipe/search")]
    public async Task<IActionResult> Index(string? term, int category = 0, int ingredient = 0)
    {
        var vm = new SearchVM
        {
            Term = term,
            CategoryId = category,
            IngredientId = ingredient,
            Results = await _search.SearchAsync(term, category, ingredient)
        };
        ViewData["FavoriteIds"] = await _recipeRepo.ReadFavoriteIdsAsync(_userManager.GetUserId(User));

        if (Request.Headers.XRequestedWith == "XMLHttpRequest")
        {
            return PartialView("_SearchResults", vm);
        }

        vm.Categories = await _categoryRepo.ReadAllAsync();
        vm.Ingredients = await _ingredientRepo.ReadAllAsync();
        return View(vm);
    }
}
