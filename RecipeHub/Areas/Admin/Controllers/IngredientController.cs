using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Models;
using RecipeHub.Services;

namespace RecipeHub.Areas.Admin.Controllers;

/// <summary>
/// Admin pages for the shared ingredient list: list, details, create, edit and delete
/// (story flows F11 and F12). Only admins can open these pages.
/// </summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class IngredientController : Controller
{
    private readonly IIngredientRepository _ingredientRepo;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="ingredientRepo">Ingredient data access.</param>
    public IngredientController(IIngredientRepository ingredientRepo)
    {
        _ingredientRepo = ingredientRepo;
    }

    /// <summary>
    /// Lists every ingredient with how many recipes use it, plus a quick add form.
    /// </summary>
    /// <returns>The ingredient list view.</returns>
    public async Task<IActionResult> Index()
    {
        return View(await _ingredientRepo.ReadAllAsync());
    }

    /// <summary>
    /// Shows one ingredient and how many recipes use it.
    /// </summary>
    /// <param name="id">The ingredient's id.</param>
    /// <returns>The details view, or a redirect to the list if it doesn't exist.</returns>
    public async Task<IActionResult> Details(int id)
    {
        var ingredient = await _ingredientRepo.ReadAsync(id);
        if (ingredient == null)
        {
            return RedirectToAction(nameof(Index));
        }
        return View(ingredient);
    }

    /// <summary>
    /// Shows the empty create form (F11).
    /// </summary>
    /// <returns>The create view.</returns>
    public IActionResult Create()
    {
        return View(new Ingredient { Unit = "g" });
    }

    /// <summary>
    /// Adds the ingredient if the data is valid and the name isn't taken (F11).
    /// </summary>
    /// <param name="ingredient">The form data.</param>
    /// <returns>A redirect to the list, or the create view with errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Unit")] Ingredient ingredient)
    {
        ingredient.Name = ingredient.Name?.Trim() ?? string.Empty;
        if (await _ingredientRepo.NameExistsAsync(ingredient.Name))
        {
            ModelState.AddModelError(nameof(ingredient.Name), "There is already an ingredient called \"" + ingredient.Name + "\".");
        }
        if (!ModelState.IsValid)
        {
            return View(ingredient);
        }

        await _ingredientRepo.CreateAsync(ingredient);
        TempData["Message"] = "\"" + ingredient.Name + "\" was added. It's now available on recipe forms.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Shows the edit form for an ingredient.
    /// </summary>
    /// <param name="id">The ingredient's id.</param>
    /// <returns>The edit view, or a redirect to the list if it doesn't exist.</returns>
    public async Task<IActionResult> Edit(int id)
    {
        var ingredient = await _ingredientRepo.ReadAsync(id);
        if (ingredient == null)
        {
            return RedirectToAction(nameof(Index));
        }
        return View(ingredient);
    }

    /// <summary>
    /// Saves a renamed ingredient or a new unit. Names must stay unique.
    /// </summary>
    /// <param name="id">The ingredient's id from the URL.</param>
    /// <param name="ingredient">The form data.</param>
    /// <returns>A redirect to the list, or the edit view with errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("IngredientId,Name,Unit")] Ingredient ingredient)
    {
        ingredient.Name = ingredient.Name?.Trim() ?? string.Empty;
        if (await _ingredientRepo.NameExistsAsync(ingredient.Name, id))
        {
            ModelState.AddModelError(nameof(ingredient.Name), "There is already an ingredient called \"" + ingredient.Name + "\".");
        }
        if (!ModelState.IsValid)
        {
            ingredient.IngredientId = id;
            return View(ingredient);
        }

        await _ingredientRepo.UpdateAsync(id, ingredient);
        TempData["Message"] = "\"" + ingredient.Name + "\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Asks the admin to confirm deleting an ingredient (F12).
    /// </summary>
    /// <param name="id">The ingredient's id.</param>
    /// <returns>The confirmation view, or a redirect to the list if it doesn't exist.</returns>
    public async Task<IActionResult> Delete(int id)
    {
        var ingredient = await _ingredientRepo.ReadAsync(id);
        if (ingredient == null)
        {
            return RedirectToAction(nameof(Index));
        }
        return View(ingredient);
    }

    /// <summary>
    /// Deletes the ingredient, unless a recipe still uses it (F12).
    /// </summary>
    /// <param name="id">The ingredient's id.</param>
    /// <returns>A redirect to the list with a success or "in use" message.</returns>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var ingredient = await _ingredientRepo.ReadAsync(id);
        if (ingredient == null)
        {
            return RedirectToAction(nameof(Index));
        }
        if (await _ingredientRepo.IsInUseAsync(id))
        {
            TempData["Error"] = "\"" + ingredient.Name + "\" is used by " + ingredient.RecipeIngredients.Count +
                " recipe(s), so it can't be deleted. Remove it from those recipes first.";
            return RedirectToAction(nameof(Index));
        }

        await _ingredientRepo.DeleteAsync(id);
        TempData["Message"] = "\"" + ingredient.Name + "\" was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
