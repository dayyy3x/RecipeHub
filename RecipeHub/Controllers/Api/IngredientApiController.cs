using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Models;
using RecipeHub.Services;

namespace RecipeHub.Controllers.Api;

/// <summary>
/// REST API for the shared ingredient list: GET, POST, PUT and DELETE on /api/ingredients.
/// Anyone can read; only admins can change the list.
/// </summary>
[Route("api/ingredients")]
[ApiController]
public class IngredientApiController : ControllerBase
{
    private readonly IIngredientRepository _ingredientRepo;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="ingredientRepo">Ingredient data access.</param>
    public IngredientApiController(IIngredientRepository ingredientRepo)
    {
        _ingredientRepo = ingredientRepo;
    }

    /// <summary>
    /// GET /api/ingredients - every ingredient, alphabetically.
    /// </summary>
    /// <returns>200 OK with the list.</returns>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var ingredients = await _ingredientRepo.ReadAllAsync();
        return Ok(ingredients.Select(ToJson));
    }

    /// <summary>
    /// GET /api/ingredients/{id} - one ingredient.
    /// </summary>
    /// <param name="id">The ingredient's id.</param>
    /// <returns>200 OK with the ingredient, or 404 Not Found.</returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var ingredient = await _ingredientRepo.ReadAsync(id);
        return ingredient == null ? NotFound(new { message = "Ingredient " + id + " was not found." }) : Ok(ToJson(ingredient));
    }

    /// <summary>
    /// POST /api/ingredients - adds an ingredient (admin only). Names must be unique.
    /// </summary>
    /// <param name="ingredient">The new ingredient as JSON: { "name": "...", "unit": "..." }.</param>
    /// <returns>201 Created, 400 Bad Request, 401 or 403.</returns>
    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post([FromBody] Ingredient ingredient)
    {
        ingredient.Name = ingredient.Name.Trim();
        if (await _ingredientRepo.NameExistsAsync(ingredient.Name))
        {
            return BadRequest(new { message = "There is already an ingredient called \"" + ingredient.Name + "\"." });
        }
        ingredient.IngredientId = 0;
        var saved = await _ingredientRepo.CreateAsync(ingredient);
        return CreatedAtAction(nameof(Get), new { id = saved.IngredientId }, ToJson(saved));
    }

    /// <summary>
    /// PUT /api/ingredients/{id} - renames an ingredient or changes its unit (admin only).
    /// </summary>
    /// <param name="id">The ingredient's id.</param>
    /// <param name="ingredient">The new values as JSON.</param>
    /// <returns>204 No Content, 400, 401, 403 or 404.</returns>
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Put(int id, [FromBody] Ingredient ingredient)
    {
        if (await _ingredientRepo.ReadAsync(id) == null)
        {
            return NotFound(new { message = "Ingredient " + id + " was not found." });
        }
        ingredient.Name = ingredient.Name.Trim();
        if (await _ingredientRepo.NameExistsAsync(ingredient.Name, id))
        {
            return BadRequest(new { message = "There is already an ingredient called \"" + ingredient.Name + "\"." });
        }
        await _ingredientRepo.UpdateAsync(id, ingredient);
        return NoContent();
    }

    /// <summary>
    /// DELETE /api/ingredients/{id} - deletes an ingredient no recipe uses (admin only).
    /// </summary>
    /// <param name="id">The ingredient's id.</param>
    /// <returns>204 No Content, 409 Conflict if a recipe uses it, 401, 403 or 404.</returns>
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        if (await _ingredientRepo.ReadAsync(id) == null)
        {
            return NotFound(new { message = "Ingredient " + id + " was not found." });
        }
        if (await _ingredientRepo.IsInUseAsync(id))
        {
            return Conflict(new { message = "This ingredient is used by a recipe and can't be deleted." });
        }
        await _ingredientRepo.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// The JSON shape for one ingredient.
    /// </summary>
    /// <param name="i">The ingredient.</param>
    /// <returns>An anonymous object for JSON.</returns>
    private static object ToJson(Ingredient i) => new
    {
        id = i.IngredientId,
        name = i.Name,
        unit = i.Unit,
        usedIn = i.RecipeIngredients.Count
    };
}
