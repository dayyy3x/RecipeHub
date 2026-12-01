using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Models;
using RecipeHub.Services;

namespace RecipeHub.Controllers.Api;

/// <summary>
/// REST API for the logged-in user's favorites: GET, POST and DELETE on /api/favorites.
/// </summary>
[Route("api/favorites")]
[ApiController]
[Authorize]
public class FavoriteApiController : ControllerBase
{
    private readonly IFavoriteRepository _favoriteRepo;
    private readonly IRecipeRepository _recipeRepo;
    private readonly UserManager<ApplicationUser> _userManager;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="favoriteRepo">Favorite data access.</param>
    /// <param name="recipeRepo">Recipe data access, used to check a recipe exists.</param>
    /// <param name="userManager">Identity's user manager, used to find the caller.</param>
    public FavoriteApiController(IFavoriteRepository favoriteRepo, IRecipeRepository recipeRepo, UserManager<ApplicationUser> userManager)
    {
        _favoriteRepo = favoriteRepo;
        _recipeRepo = recipeRepo;
        _userManager = userManager;
    }

    /// <summary>
    /// GET /api/favorites - the caller's saved recipes, most recent first.
    /// </summary>
    /// <returns>200 OK with the list, or 401 if not logged in.</returns>
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var favorites = await _favoriteRepo.ReadAllAsync(_userManager.GetUserId(User)!);
        return Ok(favorites.Select(f => new { recipeId = f.RecipeId, title = f.Recipe?.Title, savedDate = f.SavedDate }));
    }

    /// <summary>
    /// POST /api/favorites - saves a recipe. Body: { "recipeId": 5 }. Saving twice is harmless.
    /// </summary>
    /// <param name="body">The recipe to save.</param>
    /// <returns>201 Created, 404 if the recipe doesn't exist, or 401.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Post([FromBody] FavoriteBody body)
    {
        if (await _recipeRepo.ReadAsync(body.RecipeId) == null)
        {
            return NotFound(new { message = "Recipe " + body.RecipeId + " was not found." });
        }
        var favorite = await _favoriteRepo.CreateAsync(_userManager.GetUserId(User)!, body.RecipeId);
        return Created("/api/favorites", new { recipeId = favorite.RecipeId, savedDate = favorite.SavedDate });
    }

    /// <summary>
    /// DELETE /api/favorites/{recipeId} - removes a saved recipe.
    /// </summary>
    /// <param name="recipeId">The recipe to remove from favorites.</param>
    /// <returns>204 No Content, or 401.</returns>
    [HttpDelete("{recipeId:int}")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int recipeId)
    {
        await _favoriteRepo.DeleteAsync(_userManager.GetUserId(User)!, recipeId);
        return NoContent();
    }

    /// <summary>
    /// The JSON body for POST /api/favorites.
    /// </summary>
    public class FavoriteBody
    {
        /// <summary>The recipe to save.</summary>
        public int RecipeId { get; set; }
    }
}
