using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Services;

namespace RecipeHub.Areas.Admin.Controllers;

/// <summary>
/// Admin moderation: see every recipe from every author and delete ones that don't belong
/// (story flow F13). Admins can delete any recipe but can't edit other people's recipes.
/// </summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class RecipeController : Controller
{
    private readonly IRecipeRepository _recipeRepo;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="recipeRepo">Recipe data access.</param>
    public RecipeController(IRecipeRepository recipeRepo)
    {
        _recipeRepo = recipeRepo;
    }

    /// <summary>
    /// Lists every recipe regardless of author.
    /// </summary>
    /// <returns>The admin recipe list view.</returns>
    public async Task<IActionResult> Index()
    {
        return View(await _recipeRepo.ReadAllAsync());
    }

    /// <summary>
    /// Asks the admin to confirm deleting a recipe.
    /// </summary>
    /// <param name="id">The recipe's id.</param>
    /// <returns>The confirmation view, or a redirect to the list if it doesn't exist.</returns>
    public async Task<IActionResult> Delete(int id)
    {
        var recipe = await _recipeRepo.ReadAsync(id);
        if (recipe == null)
        {
            return RedirectToAction(nameof(Index));
        }
        return View(recipe);
    }

    /// <summary>
    /// Deletes the recipe and its ingredient, category and favorite links.
    /// </summary>
    /// <param name="id">The recipe's id.</param>
    /// <returns>A redirect to the admin recipe list.</returns>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var recipe = await _recipeRepo.ReadAsync(id);
        if (recipe != null)
        {
            await _recipeRepo.DeleteAsync(id);
            TempData["Message"] = "\"" + recipe.Title + "\" by " + recipe.User?.DisplayName + " was removed.";
        }
        return RedirectToAction(nameof(Index));
    }
}
