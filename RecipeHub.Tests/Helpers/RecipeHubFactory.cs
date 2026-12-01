using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using RecipeHub.Controllers;
using RecipeHub.Data;

namespace RecipeHub.Tests.Helpers;

/// <summary>
/// Starts the real RecipeHub app in memory for integration tests. It uses its own
/// SQL Server LocalDB database (a new name every run), which the app creates and seeds
/// on startup and this class deletes when the tests finish.
/// </summary>
public class RecipeHubFactory : WebApplicationFactory<HomeController>
{
    /// <summary>The name of this run's throwaway test database.</summary>
    public string DatabaseName { get; } = "RecipeHub_Tests_" + Guid.NewGuid().ToString("N")[..8];

    /// <summary>
    /// Points the app at the test database instead of the normal one.
    /// </summary>
    /// <param name="builder">The web host builder for the app under test.</param>
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:DefaultConnection",
            $"Server=(localdb)\\MSSQLLocalDB;Database={DatabaseName};Trusted_Connection=True;MultipleActiveResultSets=true");
    }

    /// <summary>
    /// Deletes the test database, then shuts the app down.
    /// </summary>
    /// <param name="disposing">True when called from Dispose.</param>
    protected override void Dispose(bool disposing)
    {
        // WebApplicationFactory calls Dispose more than once while shutting down,
        // so only delete the database the first time.
        if (disposing && !_databaseDeleted)
        {
            _databaseDeleted = true;
            using var scope = Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<ApplicationDbContext>().Database.EnsureDeleted();
        }
        base.Dispose(disposing);
    }

    private bool _databaseDeleted;
}

/// <summary>
/// Lets every integration test class share one running app (and one test database),
/// so the database is only created and seeded once.
/// </summary>
[CollectionDefinition("App")]
public class AppCollection : ICollectionFixture<RecipeHubFactory>
{
}
