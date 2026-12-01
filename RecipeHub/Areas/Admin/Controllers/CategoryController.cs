using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Models;
using RecipeHub.Services;

namespace RecipeHub.Areas.Admin.Controllers;

/// <summary>
/// Admin pages for the shared category list: list, details, create, edit and delete
/// (story flows F11 and F12, category version). Only admins can open these pages.
/// </summary>
[Area("Admin")]
[Authorize(Roles = "Admin")]
public class CategoryController : Controller
{
    private readonly ICategoryRepository _categoryRepo;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="categoryRepo">Category data access.</param>
    public CategoryController(ICategoryRepository categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    /// <summary>
    /// Lists every category with how many recipes are in it, plus a quick add form.
    /// </summary>
    /// <returns>The category list view.</returns>
    public async Task<IActionResult> Index()
    {
        return View(await _categoryRepo.ReadAllAsync());
    }

    /// <summary>
    /// Shows one category and how many recipes are in it.
    /// </summary>
    /// <param name="id">The category's id.</param>
    /// <returns>The details view, or a redirect to the list if it doesn't exist.</returns>
    public async Task<IActionResult> Details(int id)
    {
        var category = await _categoryRepo.ReadAsync(id);
        if (category == null)
        {
            return RedirectToAction(nameof(Index));
        }
        return View(category);
    }

    /// <summary>
    /// Shows the empty create form.
    /// </summary>
    /// <returns>The create view.</returns>
    public IActionResult Create()
    {
        return View(new Category());
    }

    /// <summary>
    /// Adds the category if the data is valid and the name isn't taken.
    /// </summary>
    /// <param name="category">The form data.</param>
    /// <returns>A redirect to the list, or the create view with errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description")] Category category)
    {
        category.Name = category.Name?.Trim() ?? string.Empty;
        if (await _categoryRepo.NameExistsAsync(category.Name))
        {
            ModelState.AddModelError(nameof(category.Name), "There is already a category called \"" + category.Name + "\".");
        }
        if (!ModelState.IsValid)
        {
            return View(category);
        }

        await _categoryRepo.CreateAsync(category);
        TempData["Message"] = "\"" + category.Name + "\" was added. It's now available on recipe forms.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Shows the edit form for a category.
    /// </summary>
    /// <param name="id">The category's id.</param>
    /// <returns>The edit view, or a redirect to the list if it doesn't exist.</returns>
    public async Task<IActionResult> Edit(int id)
    {
        var category = await _categoryRepo.ReadAsync(id);
        if (category == null)
        {
            return RedirectToAction(nameof(Index));
        }
        return View(category);
    }

    /// <summary>
    /// Saves a renamed category or a new description. Names must stay unique.
    /// </summary>
    /// <param name="id">The category's id from the URL.</param>
    /// <param name="category">The form data.</param>
    /// <returns>A redirect to the list, or the edit view with errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("CategoryId,Name,Description")] Category category)
    {
        category.Name = category.Name?.Trim() ?? string.Empty;
        if (await _categoryRepo.NameExistsAsync(category.Name, id))
        {
            ModelState.AddModelError(nameof(category.Name), "There is already a category called \"" + category.Name + "\".");
        }
        if (!ModelState.IsValid)
        {
            category.CategoryId = id;
            return View(category);
        }

        await _categoryRepo.UpdateAsync(id, category);
        TempData["Message"] = "\"" + category.Name + "\" was updated.";
        return RedirectToAction(nameof(Index));
    }

    /// <summary>
    /// Asks the admin to confirm deleting a category.
    /// </summary>
    /// <param name="id">The category's id.</param>
    /// <returns>The confirmation view, or a redirect to the list if it doesn't exist.</returns>
    public async Task<IActionResult> Delete(int id)
    {
        var category = await _categoryRepo.ReadAsync(id);
        if (category == null)
        {
            return RedirectToAction(nameof(Index));
        }
        return View(category);
    }

    /// <summary>
    /// Deletes the category, unless a recipe is still in it.
    /// </summary>
    /// <param name="id">The category's id.</param>
    /// <returns>A redirect to the list with a success or "in use" message.</returns>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var category = await _categoryRepo.ReadAsync(id);
        if (category == null)
        {
            return RedirectToAction(nameof(Index));
        }
        if (await _categoryRepo.IsInUseAsync(id))
        {
            TempData["Error"] = "\"" + category.Name + "\" has " + category.RecipeCategories.Count +
                " recipe(s) in it, so it can't be deleted. Move those recipes to another category first.";
            return RedirectToAction(nameof(Index));
        }

        await _categoryRepo.DeleteAsync(id);
        TempData["Message"] = "\"" + category.Name + "\" was deleted.";
        return RedirectToAction(nameof(Index));
    }
}
