using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Models;
using RecipeHub.Services;
using RecipeHub.ViewModels;

namespace RecipeHub.Controllers;

/// <summary>
/// The logged-in user's profile ("My kitchen"): their own recipes and their favorites (story flow F10).
/// </summary>
[Authorize]
public class ProfileController : Controller
{
    private readonly IRecipeRepository _recipeRepo;
    private readonly UserManager<ApplicationUser> _userManager;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="recipeRepo">Recipe data access.</param>
    /// <param name="userManager">Identity's user manager, used to load the logged-in user.</param>
    public ProfileController(IRecipeRepository recipeRepo, UserManager<ApplicationUser> userManager)
    {
        _recipeRepo = recipeRepo;
        _userManager = userManager;
    }

    /// <summary>
    /// Shows My Recipes and My Favorites for the logged-in user.
    /// </summary>
    /// <param name="tab">Which tab to open first: "recipes" (default) or "favorites".</param>
    /// <returns>The profile view.</returns>
    public async Task<IActionResult> Index(string tab = "recipes")
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
        {
            return Challenge();
        }

        var vm = new ProfileVM
        {
            User = user,
            MyRecipes = await _recipeRepo.ReadByAuthorAsync(user.Id),
            MyFavorites = await _recipeRepo.ReadFavoritesAsync(user.Id),
            ActiveTab = tab == "favorites" ? "favorites" : "recipes"
        };
        ViewData["FavoriteIds"] = vm.MyFavorites.Select(r => r.RecipeId).ToHashSet();
        return View(vm);
    }
}
