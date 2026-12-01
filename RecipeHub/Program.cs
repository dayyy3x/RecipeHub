using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecipeHub.Data;
using RecipeHub.Models;
using RecipeHub.Services;

var builder = WebApplication.CreateBuilder(args);

// Database: SQL Server through Entity Framework Core (connection string in appsettings.json).
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Accounts and roles with ASP.NET Core Identity.
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireDigit = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultTokenProviders();

// Where the login cookie sends people, and how the API answers when someone isn't allowed.
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/account/login";
    options.AccessDeniedPath = "/account/accessdenied";
    options.Events.OnRedirectToLogin = context =>
    {
        // API and AJAX calls get a 401 status instead of being redirected to the login page.
        if (context.Request.Path.StartsWithSegments("/api") || context.Request.Path.StartsWithSegments("/favorite"))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        }
        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
    options.Events.OnRedirectToAccessDenied = context =>
    {
        if (context.Request.Path.StartsWithSegments("/api"))
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        }
        context.Response.Redirect(context.RedirectUri);
        return Task.CompletedTask;
    };
});

// AJAX requests send the anti-forgery token in this header.
builder.Services.AddAntiforgery(options => options.HeaderName = "RequestVerificationToken");

// Repositories (dependency injection: controllers ask for the interface).
builder.Services.AddScoped<IRecipeRepository, DbRecipeRepository>();
builder.Services.AddScoped<IIngredientRepository, DbIngredientRepository>();
builder.Services.AddScoped<ICategoryRepository, DbCategoryRepository>();
builder.Services.AddScoped<IFavoriteRepository, DbFavoriteRepository>();
builder.Services.AddScoped<IRecipeSearchService, DbRecipeSearchService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Create the database and the demo data on first run.
await SeedData.InitializeAsync(app.Services);

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

// Admin area: /admin/ingredient/index, /admin/category/create, /admin/recipe/delete/5 ...
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Recipe}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
