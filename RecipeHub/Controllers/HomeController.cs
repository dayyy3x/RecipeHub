using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Models;
using RecipeHub.Services;
using RecipeHub.ViewModels;
using System.Diagnostics;

namespace RecipeHub.Controllers;

/// <summary>
/// The home page (featured recipe, live search and the newest recipes) and the error page.
/// </summary>
public class HomeController : Controller
{
    private readonly IRecipeRepository _recipeRepo;
    private readonly ICategoryRepository _categoryRepo;
    private readonly IIngredientRepository _ingredientRepo;
    private readonly UserManager<ApplicationUser> _userManager;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="recipeRepo">Recipe data access.</param>
    /// <param name="categoryRepo">Category data access, for the search filters.</param>
    /// <param name="ingredientRepo">Ingredient data access, for the search filters.</param>
    /// <param name="userManager">Identity's user manager, used to look up the user's favorites.</param>
    public HomeController(IRecipeRepository recipeRepo, ICategoryRepository categoryRepo,
        IIngredientRepository ingredientRepo, UserManager<ApplicationUser> userManager)
    {
        _recipeRepo = recipeRepo;
        _categoryRepo = categoryRepo;
        _ingredientRepo = ingredientRepo;
        _userManager = userManager;
    }

    /// <summary>
    /// Shows the home page: a featured recipe, the search bar and every recipe, newest first.
    /// </summary>
    /// <returns>The home view.</returns>
    public async Task<IActionResult> Index()
    {
        var recipes = await _recipeRepo.ReadAllAsync();

        // Featured = the newest recipe that has a photo (no hero if none has one).
        ViewData["Featured"] = recipes.FirstOrDefault(r => !string.IsNullOrWhiteSpace(r.ImageUrl));
        ViewData["FavoriteIds"] = await _recipeRepo.ReadFavoriteIdsAsync(_userManager.GetUserId(User));

        var vm = new SearchVM
        {
            Results = recipes,
            Categories = await _categoryRepo.ReadAllAsync(),
            Ingredients = await _ingredientRepo.ReadAllAsync()
        };
        return View(vm);
    }

    /// <summary>
    /// Shows the error page with the request id, used when something goes wrong in production.
    /// </summary>
    /// <returns>The error view.</returns>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
