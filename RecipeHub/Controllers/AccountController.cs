using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using RecipeHub.Models;
using RecipeHub.ViewModels;

namespace RecipeHub.Controllers;

/// <summary>
/// Register, log in, log out and the access denied page (story flows F04 and F05).
/// </summary>
public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    /// <summary>
    /// Creates the controller.
    /// </summary>
    /// <param name="userManager">Identity's user manager, used to create accounts.</param>
    /// <param name="signInManager">Identity's sign-in manager, used to log users in and out.</param>
    public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    /// <summary>
    /// Shows the register form.
    /// </summary>
    /// <returns>The register view.</returns>
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    /// <summary>
    /// Creates the account, puts it in the User role, signs the user in and goes to the recipes.
    /// If anything is wrong, the form comes back with what was typed and the errors.
    /// </summary>
    /// <param name="vm">The register form data.</param>
    /// <returns>A redirect to the recipe list, or the register view with errors.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        if (await _userManager.FindByEmailAsync(vm.Email) != null)
        {
            ModelState.AddModelError(nameof(vm.Email), "An account with this email already exists. Try logging in instead.");
            return View(vm);
        }

        var user = new ApplicationUser
        {
            UserName = vm.Email,
            Email = vm.Email,
            DisplayName = vm.DisplayName.Trim()
        };
        var result = await _userManager.CreateAsync(user, vm.Password);
        if (!result.Succeeded)
        {
            // Password rule failures from Identity show next to the password field.
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(nameof(vm.Password), error.Description);
            }
            return View(vm);
        }

        await _userManager.AddToRoleAsync(user, "User");
        await _signInManager.SignInAsync(user, isPersistent: false);
        TempData["Message"] = "Welcome to RecipeHub, " + user.DisplayName + "!";
        return Redirect("/recipe/index");
    }

    /// <summary>
    /// Shows the login form.
    /// </summary>
    /// <param name="returnUrl">The page to go back to after logging in.</param>
    /// <returns>The login view.</returns>
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        return View(new LoginVM { ReturnUrl = returnUrl });
    }

    /// <summary>
    /// Checks the email and password and signs the user in.
    /// </summary>
    /// <param name="vm">The login form data.</param>
    /// <returns>A redirect to the return page (or the recipe list), or the login view with an error.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginVM vm)
    {
        if (!ModelState.IsValid)
        {
            return View(vm);
        }

        var result = await _signInManager.PasswordSignInAsync(vm.Email, vm.Password, vm.RememberMe, lockoutOnFailure: false);
        if (!result.Succeeded)
        {
            // Don't say which part was wrong, so the form doesn't reveal which emails have accounts.
            ModelState.AddModelError(string.Empty, "That email and password don't match. Please try again.");
            vm.Password = string.Empty;
            return View(vm);
        }

        // Only follow return links inside this site.
        if (!string.IsNullOrEmpty(vm.ReturnUrl) && Url.IsLocalUrl(vm.ReturnUrl))
        {
            return Redirect(vm.ReturnUrl);
        }
        return Redirect("/recipe/index");
    }

    /// <summary>
    /// Logs the user out and goes back to the recipe list.
    /// </summary>
    /// <returns>A redirect to the recipe list.</returns>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return Redirect("/recipe/index");
    }

    /// <summary>
    /// Shown when a logged-in user tries to open a page they aren't allowed to see.
    /// </summary>
    /// <returns>The access denied view.</returns>
    [HttpGet]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View();
    }
}
