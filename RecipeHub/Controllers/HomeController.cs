using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Models;
using RecipeHub.Services;
using System.Diagnostics;

namespace RecipeHub.Controllers;

/// <summary>
/// The home page (featured and recently added recipes) and the error page.
/// </summary>
public class HomeController : Controller
{
    private readonly IRecipeRepository _recipeRepo;
    private readonly UserManager<ApplicationUser> _userManager;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="recipeRepo">Recipe data access.</param>
    /// <param name="userManager">Identity's user manager, used to look up the user's favorites.</param>
    public HomeController(IRecipeRepository recipeRepo, UserManager<ApplicationUser> userManager)
    {
        _recipeRepo = recipeRepo;
        _userManager = userManager;
    }

    /// <summary>
    /// Shows the home page: a featured recipe in the hero and the newest recipes below it.
    /// </summary>
    /// <returns>The home view with the recipes, newest first.</returns>
    public async Task<IActionResult> Index()
    {
        var recipes = await _recipeRepo.ReadAllAsync();

        // Featured = the most-saved recipe that has a photo (no hero if none has one).
        ViewData["Featured"] = recipes
            .Where(r => !string.IsNullOrWhiteSpace(r.ImageUrl))
            .OrderByDescending(r => r.Favorites.Count)
            .ThenByDescending(r => r.CreatedDate)
            .FirstOrDefault();
        ViewData["FavoriteIds"] = await _recipeRepo.ReadFavoriteIdsAsync(_userManager.GetUserId(User));
        return View(recipes);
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
