using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using RecipeHub.Tests.Helpers;

namespace RecipeHub.Tests.Integration;

/// <summary>
/// Integration tests that run the real app (with a throwaway LocalDB database) and check
/// pages, login protection and the Recipes REST API over HTTP.
/// </summary>
[Collection("App")]
public class PageAndApiTests
{
    private readonly RecipeHubFactory _factory;

    /// <summary>
    /// Gets the shared running app.
    /// </summary>
    /// <param name="factory">The test app, shared by every class in the "App" collection.</param>
    public PageAndApiTests(RecipeHubFactory factory)
    {
        _factory = factory;
    }

    /// <summary>
    /// Finds a seeded recipe's id by its title through the API.
    /// </summary>
    /// <param name="client">The client to use.</param>
    /// <param name="title">The recipe title.</param>
    /// <returns>The recipe's id.</returns>
    public static async Task<int> RecipeIdAsync(HttpClient client, string title)
    {
        var list = await client.GetFromJsonAsync<JsonElement>("/api/recipes");
        return list.EnumerateArray().First(r => r.GetProperty("title").GetString() == title).GetProperty("id").GetInt32();
    }

    /// <summary>The home page and recipe list load for visitors and show the seeded recipes.</summary>
    [Fact]
    public async Task PublicPages_Load()
    {
        var client = WebHelpers.NewClient(_factory);

        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/")).StatusCode);
        var list = await client.GetStringAsync("/recipe/index");
        Assert.Contains("Basil pesto pasta", list);
        Assert.Contains("Margherita pizza", list);
    }

    /// <summary>A recipe's details page shows its ingredients and steps.</summary>
    [Fact]
    public async Task DetailsPage_ShowsIngredientsAndSteps()
    {
        var client = WebHelpers.NewClient(_factory);
        var id = await RecipeIdAsync(client, "Basil pesto pasta");

        var html = await client.GetStringAsync($"/recipe/details/{id}");

        Assert.Contains("Farfalle pasta", html);
        Assert.Contains("Make the pesto", html);
    }

    /// <summary>A recipe that doesn't exist sends the visitor back to the list.</summary>
    [Fact]
    public async Task DetailsPage_UnknownId_RedirectsToList()
    {
        var response = await WebHelpers.NewClient(_factory).GetAsync("/recipe/details/999999");
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/Recipe", response.Headers.Location!.ToString());
    }

    /// <summary>Pages that need an account send visitors to the login page.</summary>
    [Theory]
    [InlineData("/recipe/create")]
    [InlineData("/profile/index")]
    public async Task ProtectedPages_RedirectVisitorsToLogin(string url)
    {
        var response = await WebHelpers.NewClient(_factory).GetAsync(url);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains("/account/login", response.Headers.Location!.ToString());
    }

    /// <summary>GET /api/recipes returns every seeded recipe as JSON.</summary>
    [Fact]
    public async Task Api_GetAll_ReturnsRecipes()
    {
        var list = await WebHelpers.NewClient(_factory).GetFromJsonAsync<JsonElement>("/api/recipes");
        var titles = list.EnumerateArray().Select(r => r.GetProperty("title").GetString()).ToList();
        Assert.True(titles.Count >= 11);
        Assert.Contains("Street-style chicken tacos", titles);
    }

    /// <summary>GET /api/recipes/{id} includes the ingredient list with units.</summary>
    [Fact]
    public async Task Api_GetOne_IncludesIngredients()
    {
        var client = WebHelpers.NewClient(_factory);
        var id = await RecipeIdAsync(client, "Basil pesto pasta");

        var recipe = await client.GetFromJsonAsync<JsonElement>($"/api/recipes/{id}");

        var ingredients = recipe.GetProperty("ingredients").EnumerateArray().ToList();
        Assert.Equal(7, ingredients.Count);
        Assert.Contains(ingredients, i => i.GetProperty("name").GetString() == "Basil" && i.GetProperty("unit").GetString() == "cups");
    }

    /// <summary>The API answers 404 for an unknown recipe and 401 when a visitor tries to create one.</summary>
    [Fact]
    public async Task Api_StatusCodes()
    {
        var client = WebHelpers.NewClient(_factory);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/api/recipes/999999")).StatusCode);
        var post = await client.PostAsJsonAsync("/api/recipes", new { title = "x" });
        Assert.Equal(HttpStatusCode.Unauthorized, post.StatusCode);
    }
}
