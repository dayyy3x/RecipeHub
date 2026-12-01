using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace RecipeHub.Tests.Helpers;

/// <summary>
/// Small helpers for integration tests: making clients, logging in and posting forms
/// with the anti-forgery token the app requires.
/// </summary>
public static class WebHelpers
{
    /// <summary>The password every demo account uses (see Data/SeedData.cs).</summary>
    public const string DemoPassword = "Recipe123!";

    /// <summary>
    /// Makes a client that keeps cookies (so logins stick) but doesn't follow redirects,
    /// so tests can check where a redirect points.
    /// </summary>
    /// <param name="factory">The running test app.</param>
    /// <returns>A new HTTP client.</returns>
    public static HttpClient NewClient(RecipeHubFactory factory)
    {
        return factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false, HandleCookies = true });
    }

    /// <summary>
    /// Pulls the anti-forgery token out of a page's HTML.
    /// </summary>
    /// <param name="html">The page HTML.</param>
    /// <returns>The token value.</returns>
    public static string Token(string html)
    {
        var match = Regex.Match(html, "name=\"__RequestVerificationToken\" type=\"hidden\" value=\"([^\"]+)\"");
        if (!match.Success)
        {
            match = Regex.Match(html, "name=\"request-verification-token\" content=\"([^\"]+)\"");
        }
        Assert.True(match.Success, "No anti-forgery token found on the page.");
        return match.Groups[1].Value;
    }

    /// <summary>
    /// Opens a page, then posts a form to a URL with that page's anti-forgery token added.
    /// </summary>
    /// <param name="client">The client to use.</param>
    /// <param name="pageUrl">The page that holds the form (for its token).</param>
    /// <param name="postUrl">Where the form posts to.</param>
    /// <param name="fields">The form fields.</param>
    /// <returns>The response to the POST.</returns>
    public static async Task<HttpResponseMessage> PostFormAsync(HttpClient client, string pageUrl, string postUrl,
        IEnumerable<KeyValuePair<string, string>> fields)
    {
        var page = await client.GetStringAsync(pageUrl);
        var all = fields.ToList();
        all.Add(new("__RequestVerificationToken", Token(page)));
        return await client.PostAsync(postUrl, new FormUrlEncodedContent(all));
    }

    /// <summary>
    /// Logs a demo account in and checks it worked.
    /// </summary>
    /// <param name="client">The client to log in with.</param>
    /// <param name="email">The demo account's email.</param>
    public static async Task LoginAsync(HttpClient client, string email)
    {
        var response = await PostFormAsync(client, "/account/login", "/account/login", new Dictionary<string, string>
        {
            ["Email"] = email,
            ["Password"] = DemoPassword
        });
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
    }
}
