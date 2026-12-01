using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Models;
using RecipeHub.Services;

namespace RecipeHub.Controllers.Api;

/// <summary>
/// REST API for the shared category list: GET, POST, PUT and DELETE on /api/categories.
/// Anyone can read; only admins can change the list.
/// </summary>
[Route("api/categories")]
[ApiController]
public class CategoryApiController : ControllerBase
{
    private readonly ICategoryRepository _categoryRepo;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="categoryRepo">Category data access.</param>
    public CategoryApiController(ICategoryRepository categoryRepo)
    {
        _categoryRepo = categoryRepo;
    }

    /// <summary>
    /// GET /api/categories - every category, alphabetically.
    /// </summary>
    /// <returns>200 OK with the list.</returns>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var categories = await _categoryRepo.ReadAllAsync();
        return Ok(categories.Select(ToJson));
    }

    /// <summary>
    /// GET /api/categories/{id} - one category.
    /// </summary>
    /// <param name="id">The category's id.</param>
    /// <returns>200 OK with the category, or 404 Not Found.</returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var category = await _categoryRepo.ReadAsync(id);
        return category == null ? NotFound(new { message = "Category " + id + " was not found." }) : Ok(ToJson(category));
    }

    /// <summary>
    /// POST /api/categories - adds a category (admin only). Names must be unique.
    /// </summary>
    /// <param name="category">The new category as JSON: { "name": "...", "description": "..." }.</param>
    /// <returns>201 Created, 400 Bad Request, 401 or 403.</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post([FromBody] Category category)
    {
        category.Name = category.Name.Trim();
        if (await _categoryRepo.NameExistsAsync(category.Name))
        {
            return BadRequest(new { message = "There is already a category called \"" + category.Name + "\"." });
        }
        category.CategoryId = 0;
        var saved = await _categoryRepo.CreateAsync(category);
        return CreatedAtAction(nameof(Get), new { id = saved.CategoryId }, ToJson(saved));
    }

    /// <summary>
    /// PUT /api/categories/{id} - renames a category or changes its description (admin only).
    /// </summary>
    /// <param name="id">The category's id.</param>
    /// <param name="category">The new values as JSON.</param>
    /// <returns>204 No Content, 400, 401, 403 or 404.</returns>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Put(int id, [FromBody] Category category)
    {
        if (await _categoryRepo.ReadAsync(id) == null)
        {
            return NotFound(new { message = "Category " + id + " was not found." });
        }
        category.Name = category.Name.Trim();
        if (await _categoryRepo.NameExistsAsync(category.Name, id))
        {
            return BadRequest(new { message = "There is already a category called \"" + category.Name + "\"." });
        }
        await _categoryRepo.UpdateAsync(id, category);
        return NoContent();
    }

    /// <summary>
    /// DELETE /api/categories/{id} - deletes a category with no recipes in it (admin only).
    /// </summary>
    /// <param name="id">The category's id.</param>
    /// <returns>204 No Content, 409 Conflict if recipes are in it, 401, 403 or 404.</returns>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _categoryRepo.ReadAsync(id) == null)
        {
            return NotFound(new { message = "Category " + id + " was not found." });
        }
        if (await _categoryRepo.IsInUseAsync(id))
        {
            return Conflict(new { message = "Recipes are in this category, so it can't be deleted." });
        }
        await _categoryRepo.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// The JSON shape for one category.
    /// </summary>
    /// <param name="c">The category.</param>
    /// <returns>An anonymous object for JSON.</returns>
    private static object ToJson(Category c) => new
    {
        id = c.CategoryId,
        name = c.Name,
        description = c.Description,
        recipeCount = c.RecipeCategories.Count
    };
}
