using Microsoft.AspNetCore.Mvc;
using RecipeHub.Models;
using System.Diagnostics;

namespace RecipeHub.Controllers;

/// <summary>
/// The home page and the error page.
/// </summary>
public class HomeController : Controller
{
    /// <summary>
    /// Shows the home page.
    /// </summary>
    /// <returns>The home view.</returns>
    public IActionResult Index()
    {
        return View();
    }

    /// <summary>
    /// Shows the error page with the request id, used when something goes wrong in production.
    /// </summary>
    /// <returns>The error view.</returns>
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
