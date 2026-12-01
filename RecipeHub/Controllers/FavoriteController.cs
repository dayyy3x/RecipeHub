using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Models;
using RecipeHub.Services;

namespace RecipeHub.Controllers;

/// <summary>
/// The save/unsave button behind AJAX feature 3 (story flow F09).
/// </summary>
public class FavoriteController : Controller
{
    private readonly IFavoriteRepository _favoriteRepo;
    private readonly IRecipeRepository _recipeRepo;
    private readonly UserManager<ApplicationUser> _userManager;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="favoriteRepo">Favorite data access.</param>
    /// <param name="recipeRepo">Recipe data access, used to check the recipe exists.</param>
    /// <param name="userManager">Identity's user manager, used to find the logged-in user.</param>
    public FavoriteController(IFavoriteRepository favoriteRepo, IRecipeRepository recipeRepo, UserManager<ApplicationUser> userManager)
    {
        _favoriteRepo = favoriteRepo;
        _recipeRepo = recipeRepo;
        _userManager = userManager;
    }

    /// <summary>
    /// POST /favorite/toggle/{id} - saves the recipe if it isn't saved, or removes it if it is.
    /// Visitors get 401 with a login link instead of an error page.
    /// </summary>
    /// <param name="id">The recipe's id.</param>
    /// <returns>JSON { isFavorite, message }, 401 for visitors, or 404 if the recipe doesn't exist.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Toggle(int id)
    {
        var userId = _userManager.GetUserId(User);
        if (userId == null)
        {
            // favorite.js adds the current page as the return URL so the user comes back here.
            return Unauthorized(new { message = "Log in to save recipes.", loginUrl = "/account/login" });
        }

        var recipe = await _recipeRepo.ReadAsync(id);
        if (recipe == null)
        {
            return NotFound(new { message = "That recipe no longer exists." });
        }

        var isFavorite = await _favoriteRepo.ToggleAsync(userId, id);
        return Json(new
        {
            isFavorite,
            message = isFavorite ? "\"" + recipe.Title + "\" saved to your favorites." : "\"" + recipe.Title + "\" removed from your favorites."
        });
    }
}
