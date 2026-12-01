using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Helpers;
using RecipeHub.Models;
using RecipeHub.Services;
using RecipeHub.ViewModels;

namespace RecipeHub.Controllers;

/// <summary>
/// Browse, view, create, edit and delete recipes (story flows F01, F03, F06, F07 and F08).
/// </summary>
public class RecipeController : Controller
{
    private readonly IRecipeRepository _recipeRepo;
    private readonly IIngredientRepository _ingredientRepo;
    private readonly ICategoryRepository _categoryRepo;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="recipeRepo">Recipe data access.</param>
    /// <param name="ingredientRepo">Ingredient data access, for the form dropdowns.</param>
    /// <param name="categoryRepo">Category data access, for the form checkboxes.</param>
    /// <param name="userManager">Identity's user manager, used to find the logged-in user.</param>
    /// <param name="env">The hosting environment, used to find the wwwroot folder for uploaded photos.</param>
    public RecipeController(IRecipeRepository recipeRepo, IIngredientRepository ingredientRepo,
        ICategoryRepository categoryRepo, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
    {
        _recipeRepo = recipeRepo;
        _ingredientRepo = ingredientRepo;
        _categoryRepo = categoryRepo;
        _userManager = userManager;
        _env = env;
    }

    /// <summary>
    /// Lists every recipe, newest first (F01).
    /// </summary>
    /// <returns>The recipe list view.</returns>
    public async Task<IActionResult> Index()
    {
        var recipes = await _recipeRepo.ReadAllAsync();
        ViewData["FavoriteIds"] = await _recipeRepo.ReadFavoriteIdsAsync(_userManager.GetUserId(User));
        return View(recipes);
    }

    /// <summary>
    /// Shows one recipe with its ingredients, categories and steps (F03).
    /// </summary>
    /// <param name="id">The recipe's id.</param>
    /// <returns>The details view, or a redirect to the list if the recipe doesn't exist.</returns>
    public async Task<IActionResult> Details(int id)
    {
        var recipe = await _recipeRepo.ReadAsync(id);
        if (recipe == null)
        {
            TempData["Error"] = "We couldn't find that recipe. It may have been deleted.";
            return RedirectToAction(nameof(Index));
        }

        var userId = _userManager.GetUserId(User);
        ViewData["IsOwner"] = userId != null && recipe.UserId == userId;
        ViewData["FavoriteIds"] = await _recipeRepo.ReadFavoriteIdsAsync(userId);
        return View(recipe);
    }

    /// <summary>
    /// Shows an empty recipe form with one ingredient row (F06).
    /// </summary>
    /// <returns>The create view.</returns>
    [Authorize]
    public async Task<IActionResult> Create()
    {
        var vm = new RecipeFormVM();
        vm.Ingredients.Add(new IngredientRowVM());
        await FillListsAsync(vm);
        return View(vm);
    }

    /// <summary>
    /// Saves a new recipe with its ingredient and category links, then shows it (F06).
    /// </summary>
    /// <param name="vm">The recipe form data.</param>
    /// <returns>A redirect to the new recipe, or the form again with errors.</returns>
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RecipeFormVM vm)
    {
        CheckRows(vm);
        CheckPhoto(vm);
        if (!ModelState.IsValid)
        {
            await FillListsAsync(vm);
            return View(vm);
        }

        // An uploaded photo wins over a pasted link.
        if (vm.Photo != null && vm.Photo.Length > 0)
        {
            vm.ImageUrl = await ImageUploadHelper.SaveAsync(vm.Photo, _env.WebRootPath);
        }

        var userId = _userManager.GetUserId(User)!;
        var recipe = await _recipeRepo.CreateAsync(vm.ToRecipe(userId));
        TempData["Message"] = "Your recipe is live. Thanks for sharing!";
        return RedirectToAction(nameof(Details), new { id = recipe.RecipeId });
    }

    /// <summary>
    /// Shows the edit form filled in with the recipe's current values (F07).
    /// Only the author can edit.
    /// </summary>
    /// <param name="id">The recipe's id.</param>
    /// <returns>The edit view, or a redirect if the recipe is missing or belongs to someone else.</returns>
    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        var recipe = await _recipeRepo.ReadAsync(id);
        if (recipe == null)
        {
            TempData["Error"] = "We couldn't find that recipe.";
            return RedirectToAction(nameof(Index));
        }
        if (recipe.UserId != _userManager.GetUserId(User))
        {
            TempData["Error"] = "Access denied: only the recipe's author can edit it.";
            return RedirectToAction(nameof(Details), new { id });
        }

        var vm = RecipeFormVM.FromRecipe(recipe);
        await FillListsAsync(vm);
        return View(vm);
    }

    /// <summary>
    /// Saves the edited recipe (F07). The author check runs again on the server.
    /// </summary>
    /// <param name="id">The recipe's id from the URL.</param>
    /// <param name="vm">The edited form data.</param>
    /// <returns>A redirect to the recipe, or the form again with errors.</returns>
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, RecipeFormVM vm)
    {
        var existing = await _recipeRepo.ReadAsync(id);
        if (existing == null)
        {
            TempData["Error"] = "We couldn't find that recipe.";
            return RedirectToAction(nameof(Index));
        }
        var userId = _userManager.GetUserId(User)!;
        if (existing.UserId != userId)
        {
            TempData["Error"] = "Access denied: only the recipe's author can edit it.";
            return RedirectToAction(nameof(Details), new { id });
        }

        CheckRows(vm);
        CheckPhoto(vm);
        if (!ModelState.IsValid)
        {
            vm.RecipeId = id;
            await FillListsAsync(vm);
            return View(vm);
        }

        // Work out the photo: a new upload replaces the old one, "remove" clears it,
        // otherwise whatever is in the link box is kept.
        if (vm.Photo != null && vm.Photo.Length > 0)
        {
            vm.ImageUrl = await ImageUploadHelper.SaveAsync(vm.Photo, _env.WebRootPath);
        }
        else if (vm.RemovePhoto)
        {
            vm.ImageUrl = null;
        }
        if (existing.ImageUrl != vm.ImageUrl)
        {
            // The old file is no longer used by this recipe, so tidy it up.
            ImageUploadHelper.DeleteIfUploaded(existing.ImageUrl, _env.WebRootPath);
        }

        await _recipeRepo.UpdateAsync(id, vm.ToRecipe(userId));
        TempData["Message"] = "Your changes are saved.";
        return RedirectToAction(nameof(Details), new { id });
    }

    /// <summary>
    /// Asks the author to confirm deleting a recipe (F08).
    /// </summary>
    /// <param name="id">The recipe's id.</param>
    /// <returns>The confirmation view, or a redirect if the recipe is missing or not the user's.</returns>
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        var recipe = await _recipeRepo.ReadAsync(id);
        if (recipe == null)
        {
            TempData["Error"] = "We couldn't find that recipe.";
            return RedirectToAction(nameof(Index));
        }
        if (recipe.UserId != _userManager.GetUserId(User))
        {
            TempData["Error"] = "Access denied: only the recipe's author can delete it.";
            return RedirectToAction(nameof(Details), new { id });
        }
        return View(recipe);
    }

    /// <summary>
    /// Deletes the recipe and its ingredient, category and favorite links after the author confirms (F08).
    /// </summary>
    /// <param name="id">The recipe's id.</param>
    /// <returns>A redirect to the recipe list.</returns>
    [HttpPost, ActionName("Delete")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var recipe = await _recipeRepo.ReadAsync(id);
        if (recipe == null)
        {
            return RedirectToAction(nameof(Index));
        }
        if (recipe.UserId != _userManager.GetUserId(User))
        {
            TempData["Error"] = "Access denied: only the recipe's author can delete it.";
            return RedirectToAction(nameof(Details), new { id });
        }

        await _recipeRepo.DeleteAsync(id);
        ImageUploadHelper.DeleteIfUploaded(recipe.ImageUrl, _env.WebRootPath);
        TempData["Message"] = "\"" + recipe.Title + "\" was deleted.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Server-side rules the data annotations can't express: at least one ingredient row,
    /// no ingredient listed twice, at least one category, and only real ingredients and categories.
    /// </summary>
    /// <param name="vm">The submitted form; errors are added to ModelState.</param>
    private void CheckRows(RecipeFormVM vm)
    {
        if (vm.Ingredients.Count == 0)
        {
            ModelState.AddModelError(nameof(vm.Ingredients), "Add at least one ingredient.");
        }
        var duplicates = vm.Ingredients.Where(r => r.IngredientId > 0)
            .GroupBy(r => r.IngredientId).Any(g => g.Count() > 1);
        if (duplicates)
        {
            ModelState.AddModelError(nameof(vm.Ingredients), "Each ingredient can only be listed once. Combine the amounts into one row.");
        }
        if (vm.CategoryIds.Count == 0)
        {
            ModelState.AddModelError(nameof(vm.CategoryIds), "Pick at least one category.");
        }
    }

    /// <summary>
    /// Checks the optional uploaded photo's type, size and content.
    /// </summary>
    /// <param name="vm">The submitted form; an error is added to ModelState if the photo is no good.</param>
    private void CheckPhoto(RecipeFormVM vm)
    {
        var error = ImageUploadHelper.Validate(vm.Photo);
        if (error != null)
        {
            ModelState.AddModelError(nameof(vm.Photo), error);
        }
    }

    /// <summary>
    /// Loads the ingredient and category lists the form's dropdowns and checkboxes need.
    /// </summary>
    /// <param name="vm">The form view model to fill.</param>
    private async Task FillListsAsync(RecipeFormVM vm)
    {
        vm.AllIngredients = await _ingredientRepo.ReadAllAsync();
        vm.AllCategories = await _categoryRepo.ReadAllAsync();
        if (vm.Ingredients.Count == 0)
        {
            vm.Ingredients.Add(new IngredientRowVM());
        }
    }
}
