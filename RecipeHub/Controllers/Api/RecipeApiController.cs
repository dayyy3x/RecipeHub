using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Helpers;
using RecipeHub.Models;
using RecipeHub.Services;
using RecipeHub.ViewModels;

namespace RecipeHub.Controllers.Api;

/// <summary>
/// REST API for recipes: GET, POST, PUT and DELETE on /api/recipes.
/// Answers with JSON and standard status codes.
/// </summary>
[Route("api/recipes")]
[ApiController]
public class RecipeApiController : ControllerBase
{
    private readonly IRecipeRepository _recipeRepo;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="recipeRepo">Recipe data access.</param>
    /// <param name="userManager">Identity's user manager, used to find the caller.</param>
    /// <param name="env">The hosting environment, used to delete a recipe's uploaded photo.</param>
    public RecipeApiController(IRecipeRepository recipeRepo, UserManager<ApplicationUser> userManager, IWebHostEnvironment env)
    {
        _recipeRepo = recipeRepo;
        _userManager = userManager;
        _env = env;
    }

    /// <summary>
    /// GET /api/recipes - every recipe as a short summary.
    /// </summary>
    /// <returns>200 OK with the list.</returns>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var recipes = await _recipeRepo.ReadAllAsync();
        return Ok(recipes.Select(Summary));
    }

    /// <summary>
    /// GET /api/recipes/{id} - one recipe with its ingredients and categories.
    /// </summary>
    /// <param name="id">The recipe's id.</param>
    /// <returns>200 OK with the recipe, or 404 Not Found.</returns>
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var recipe = await _recipeRepo.ReadAsync(id);
        if (recipe == null)
        {
            return NotFound(new { message = "Recipe " + id + " was not found." });
        }
        return Ok(Full(recipe));
    }

    /// <summary>
    /// POST /api/recipes - creates a recipe for the logged-in user.
    /// </summary>
    /// <param name="input">The new recipe as JSON.</param>
    /// <returns>201 Created with the new recipe, 400 Bad Request, or 401 if not logged in.</returns>
    [HttpPost]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post([FromBody] RecipeInputDto input)
    {
        // [ApiController] already returns 400 for invalid annotations; this checks the extra rule.
        if (input.Ingredients.GroupBy(i => i.IngredientId).Any(g => g.Count() > 1))
        {
            return BadRequest(new { message = "Each ingredient can only be listed once." });
        }

        var recipe = ToRecipe(input, _userManager.GetUserId(User)!);
        var saved = await _recipeRepo.CreateAsync(recipe);
        var full = await _recipeRepo.ReadAsync(saved.RecipeId);
        return CreatedAtAction(nameof(Get), new { id = saved.RecipeId }, Full(full!));
    }

    /// <summary>
    /// PUT /api/recipes/{id} - replaces a recipe. Only the author may do this.
    /// </summary>
    /// <param name="id">The recipe's id.</param>
    /// <param name="input">The new values as JSON.</param>
    /// <returns>204 No Content, 400, 401, 403 Forbidden or 404 Not Found.</returns>
    [HttpPut("{id:int}")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Put(int id, [FromBody] RecipeInputDto input)
    {
        var existing = await _recipeRepo.ReadAsync(id);
        if (existing == null)
        {
            return NotFound(new { message = "Recipe " + id + " was not found." });
        }
        var userId = _userManager.GetUserId(User)!;
        if (existing.UserId != userId)
        {
            return Forbid();
        }
        if (input.Ingredients.GroupBy(i => i.IngredientId).Any(g => g.Count() > 1))
        {
            return BadRequest(new { message = "Each ingredient can only be listed once." });
        }

        await _recipeRepo.UpdateAsync(id, ToRecipe(input, userId));
        return NoContent();
    }

    /// <summary>
    /// DELETE /api/recipes/{id} - deletes a recipe. Allowed for the author or an admin.
    /// </summary>
    /// <param name="id">The recipe's id.</param>
    /// <returns>204 No Content, 401, 403 Forbidden or 404 Not Found.</returns>
    [HttpDelete("{id:int}")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _recipeRepo.ReadAsync(id);
        if (existing == null)
        {
            return NotFound(new { message = "Recipe " + id + " was not found." });
        }
        if (existing.UserId != _userManager.GetUserId(User) && !User.IsInRole("Admin"))
        {
            return Forbid();
        }
        await _recipeRepo.DeleteAsync(id);
        ImageUploadHelper.DeleteIfUploaded(existing.ImageUrl, _env.WebRootPath);
        return NoContent();
    }

    /// <summary>
    /// Copies an API body into a Recipe entity with its link rows.
    /// </summary>
    /// <param name="input">The JSON body.</param>
    /// <param name="userId">The author's id.</param>
    /// <returns>A recipe ready to save.</returns>
    private static Recipe ToRecipe(RecipeInputDto input, string userId)
    {
        var recipe = new Recipe
        {
            Title = input.Title, Description = input.Description, Instructions = input.Instructions,
            ImageUrl = input.ImageUrl, PrepTime = input.PrepTime, CookTime = input.CookTime,
            Servings = input.Servings, UserId = userId
        };
        foreach (var row in input.Ingredients)
        {
            recipe.RecipeIngredients.Add(new RecipeIngredient { IngredientId = row.IngredientId, Quantity = row.Quantity, Notes = row.Notes });
        }
        foreach (var categoryId in input.CategoryIds.Distinct())
        {
            recipe.RecipeCategories.Add(new RecipeCategory { CategoryId = categoryId });
        }
        return recipe;
    }

    /// <summary>
    /// The short JSON shape used in lists. Avoids sending the entity graph (which has loops).
    /// </summary>
    /// <param name="r">The recipe.</param>
    /// <returns>An anonymous object for JSON.</returns>
    private static object Summary(Recipe r) => new
    {
        id = r.RecipeId,
        title = r.Title,
        description = r.Description,
        imageUrl = r.ImageUrl,
        totalTime = r.TotalTime,
        author = r.User?.DisplayName,
        categories = r.RecipeCategories.Select(rc => rc.Category?.Name)
    };

    /// <summary>
    /// The full JSON shape for one recipe.
    /// </summary>
    /// <param name="r">The recipe with its links loaded.</param>
    /// <returns>An anonymous object for JSON.</returns>
    private static object Full(Recipe r) => new
    {
        id = r.RecipeId,
        title = r.Title,
        description = r.Description,
        instructions = r.Instructions,
        imageUrl = r.ImageUrl,
        prepTime = r.PrepTime,
        cookTime = r.CookTime,
        servings = r.Servings,
        createdDate = r.CreatedDate,
        author = r.User?.DisplayName,
        categories = r.RecipeCategories.Select(rc => new { id = rc.CategoryId, name = rc.Category?.Name }),
        ingredients = r.RecipeIngredients.Select(ri => new
        {
            id = ri.IngredientId,
            name = ri.Ingredient?.Name,
            unit = ri.Ingredient?.Unit,
            quantity = ri.Quantity,
            notes = ri.Notes
        })
    };
}
