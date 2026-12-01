using System.Net;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using RecipeHub.Tests.Helpers;

namespace RecipeHub.Tests.Integration;

/// <summary>
/// End-to-end tests of the account pages and the recipe create / edit / delete flow,
/// including author-only access and the optional photo upload.
/// </summary>
[Collection("App")]
public class AccountAndRecipeFlowTests
{
    private readonly RecipeHubFactory _factory;

    /// <summary>
    /// Gets the shared running app.
    /// </summary>
    /// <param name="factory">The test app.</param>
    public AccountAndRecipeFlowTests(RecipeHubFactory factory)
    {
        _factory = factory;
    }

    /// <summary>A wrong password shows the error on the login page instead of signing in.</summary>
    [Fact]
    public async Task Login_WrongPassword_ShowsError()
    {
        var client = WebHelpers.NewClient(_factory);
        var response = await WebHelpers.PostFormAsync(client, "/account/login", "/account/login", new Dictionary<string, string>
        {
            ["Email"] = "maya@recipehub.test",
            ["Password"] = "NotThePassword1"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("don&#x27;t match", await response.Content.ReadAsStringAsync());
    }

    /// <summary>Registering with an email that's already used shows an error.</summary>
    [Fact]
    public async Task Register_DuplicateEmail_ShowsError()
    {
        var client = WebHelpers.NewClient(_factory);
        var response = await WebHelpers.PostFormAsync(client, "/account/register", "/account/register", new Dictionary<string, string>
        {
            ["DisplayName"] = "Copy Cat",
            ["Email"] = "maya@recipehub.test",
            ["Password"] = "Password123",
            ["ConfirmPassword"] = "Password123"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("already exists", await response.Content.ReadAsStringAsync());
    }

    /// <summary>A new account is created, signed in and sent to the recipe list.</summary>
    [Fact]
    public async Task Register_NewAccount_SignsInAndRedirects()
    {
        var client = WebHelpers.NewClient(_factory);
        var response = await WebHelpers.PostFormAsync(client, "/account/register", "/account/register", new Dictionary<string, string>
        {
            ["DisplayName"] = "Test Cook",
            ["Email"] = $"cook{Guid.NewGuid():N}@recipehub.test",
            ["Password"] = "Password123",
            ["ConfirmPassword"] = "Password123"
        });

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal("/recipe/index", response.Headers.Location!.ToString());
        Assert.Equal(HttpStatusCode.OK, (await client.GetAsync("/profile/index")).StatusCode);
    }

    /// <summary>
    /// Reads the ingredient and category ids from the create form, so tests use real ids.
    /// </summary>
    /// <param name="html">The create page HTML.</param>
    /// <returns>The first ingredient id and the first category id on the form.</returns>
    private static (string ingredientId, string categoryId) FormIds(string html)
    {
        var ingredient = Regex.Match(html, "<option value=\"([1-9][0-9]*)\" data-unit=").Groups[1].Value;
        var category = Regex.Match(html, "name=\"CategoryIds\" value=\"([0-9]+)\"").Groups[1].Value;
        return (ingredient, category);
    }

    /// <summary>The fields of a valid recipe form.</summary>
    private static Dictionary<string, string> RecipeFields(string title, string ingredientId, string categoryId) => new()
    {
        ["Title"] = title,
        ["Description"] = "Made by the tests.",
        ["Instructions"] = "Step: Do the thing.",
        ["PrepTime"] = "5",
        ["CookTime"] = "5",
        ["Servings"] = "2",
        ["CategoryIds"] = categoryId,
        ["Ingredients[0].IngredientId"] = ingredientId,
        ["Ingredients[0].Quantity"] = "2",
        ["Ingredients[0].Notes"] = "test"
    };

    /// <summary>
    /// The full author flow: create a recipe, edit it, check another user can't edit it, then delete it.
    /// </summary>
    [Fact]
    public async Task Author_CanCreateEditAndDelete_OthersCannotEdit()
    {
        var maya = WebHelpers.NewClient(_factory);
        await WebHelpers.LoginAsync(maya, "maya@recipehub.test");
        var (ingredientId, categoryId) = FormIds(await maya.GetStringAsync("/recipe/create"));

        // Create
        var created = await WebHelpers.PostFormAsync(maya, "/recipe/create", "/recipe/create",
            RecipeFields("Test flow toast", ingredientId, categoryId));
        Assert.Equal(HttpStatusCode.Redirect, created.StatusCode);
        var detailsUrl = created.Headers.Location!.ToString();
        var id = Regex.Match(detailsUrl, @"(\d+)$").Value;
        Assert.Contains("Test flow toast", await maya.GetStringAsync(detailsUrl));

        // Another user is turned away from the edit page
        var alex = WebHelpers.NewClient(_factory);
        await WebHelpers.LoginAsync(alex, "alex@recipehub.test");
        var alexEdit = await alex.GetAsync($"/recipe/edit/{id}");
        Assert.Equal(HttpStatusCode.Redirect, alexEdit.StatusCode);
        Assert.Contains($"/Details/{id}", alexEdit.Headers.Location!.ToString());

        // The author can edit
        var fields = RecipeFields("Test flow toast, improved", ingredientId, categoryId);
        var edited = await WebHelpers.PostFormAsync(maya, $"/recipe/edit/{id}", $"/recipe/edit/{id}", fields);
        Assert.Equal(HttpStatusCode.Redirect, edited.StatusCode);
        Assert.Contains("Test flow toast, improved", await maya.GetStringAsync(detailsUrl));

        // The author can delete, and then the recipe is gone
        var deleted = await WebHelpers.PostFormAsync(maya, $"/recipe/delete/{id}", $"/recipe/delete/{id}", new Dictionary<string, string>());
        Assert.Equal(HttpStatusCode.Redirect, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await maya.GetAsync($"/api/recipes/{id}")).StatusCode);
    }

    /// <summary>The server refuses a recipe with no category and keeps what was typed.</summary>
    [Fact]
    public async Task Create_WithoutCategory_ShowsErrorAndKeepsInput()
    {
        var maya = WebHelpers.NewClient(_factory);
        await WebHelpers.LoginAsync(maya, "maya@recipehub.test");
        var (ingredientId, _) = FormIds(await maya.GetStringAsync("/recipe/create"));
        var fields = RecipeFields("No category soup", ingredientId, "0");
        fields.Remove("CategoryIds");

        var response = await WebHelpers.PostFormAsync(maya, "/recipe/create", "/recipe/create", fields);
        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Pick at least one category.", html);
        Assert.Contains("value=\"No category soup\"", html);
    }

    /// <summary>
    /// Uploading a photo saves it under /uploads/recipes, the page shows it, and deleting
    /// the recipe deletes the file.
    /// </summary>
    [Fact]
    public async Task Create_WithUploadedPhoto_SavesAndCleansUp()
    {
        var maya = WebHelpers.NewClient(_factory);
        await WebHelpers.LoginAsync(maya, "maya@recipehub.test");
        var page = await maya.GetStringAsync("/recipe/create");
        var (ingredientId, categoryId) = FormIds(page);

        // Build a multipart form the same way the browser does for a file upload.
        using var form = new MultipartFormDataContent();
        foreach (var (key, value) in RecipeFields("Photo test pancakes", ingredientId, categoryId))
        {
            form.Add(new StringContent(value), key);
        }
        form.Add(new StringContent(WebHelpers.Token(page)), "__RequestVerificationToken");
        var jpeg = new byte[] { 0xFF, 0xD8, 0xFF, 0xE0, 0, 0x10, 0x4A, 0x46, 0x49, 0x46, 0, 1, 2, 3 };
        var file = new ByteArrayContent(jpeg);
        file.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
        form.Add(file, "Photo", "pancakes.jpg");

        var created = await maya.PostAsync("/recipe/create", form);
        Assert.Equal(HttpStatusCode.Redirect, created.StatusCode);
        var detailsUrl = created.Headers.Location!.ToString();
        var id = Regex.Match(detailsUrl, @"(\d+)$").Value;

        var src = Regex.Match(await maya.GetStringAsync(detailsUrl), "src=\"(/uploads/recipes/[^\"]+)\"").Groups[1].Value;
        Assert.False(string.IsNullOrEmpty(src));
        Assert.Equal(HttpStatusCode.OK, (await maya.GetAsync(src)).StatusCode);

        await WebHelpers.PostFormAsync(maya, $"/recipe/delete/{id}", $"/recipe/delete/{id}", new Dictionary<string, string>());
        Assert.Equal(HttpStatusCode.NotFound, (await maya.GetAsync(src)).StatusCode);
    }
}
