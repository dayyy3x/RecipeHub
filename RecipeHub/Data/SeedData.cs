using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RecipeHub.Models;

namespace RecipeHub.Data;

/// <summary>
/// Creates the database, the two roles, demo accounts and sample recipes the first
/// time the app runs, so there is something to look at right away.
/// </summary>
/// <remarks>
/// Demo accounts (local development only):
///   admin@recipehub.test / Recipe123!  (Admin role)
///   maya@recipehub.test  / Recipe123!
///   alex@recipehub.test  / Recipe123!
///   jordan@recipehub.test / Recipe123!
/// </remarks>
public static class SeedData
{
    /// <summary>The password every demo account uses.</summary>
    public const string DemoPassword = "Recipe123!";

    /// <summary>The two roles the app uses.</summary>
    public static readonly string[] Roles = { "Admin", "User" };

    /// <summary>
    /// Applies any pending migrations and adds any demo data that isn't there yet
    /// (matched by name), so it is safe to run on every start.
    /// </summary>
    /// <param name="services">The app's service provider, used to get the database and Identity managers.</param>
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        await db.Database.MigrateAsync();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        var admin = await EnsureUserAsync(userManager, "admin@recipehub.test", "RecipeHub Admin", "Keeping the pantry tidy.", "Admin");
        var maya = await EnsureUserAsync(userManager, "maya@recipehub.test", "Maya Chen", "Home cook. Weekend baker. Always sharing.", "User");
        var alex = await EnsureUserAsync(userManager, "alex@recipehub.test", "Alex Rivera", "Bowls, greens and anything with lime.", "User");
        var jordan = await EnsureUserAsync(userManager, "jordan@recipehub.test", "Jordan Lee", "Breakfast is the best meal. Fight me.", "User");

        // True the very first time (empty database); used for the starting favorites below.
        var firstRun = !await db.Recipes.AnyAsync();

        // Categories and ingredients are matched by name: existing rows are reused and
        // missing ones are added, so new demo data can be added to an existing database.
        var categories = (await db.Categories.ToListAsync()).ToDictionary(c => c.Name);
        void Cat(string name, string description)
        {
            if (!categories.ContainsKey(name))
            {
                categories[name] = new Category { Name = name, Description = description };
                db.Categories.Add(categories[name]);
            }
        }
        Cat("Breakfast", "Morning meals and brunch."); Cat("Lunch", "Bowls, salads and midday plates.");
        Cat("Dinner", "Evening meals."); Cat("Vegetarian", "No meat or fish."); Cat("Dessert", "Something sweet.");

        var ingredients = (await db.Ingredients.ToListAsync()).ToDictionary(i => i.Name);
        void Add(string name, string unit)
        {
            if (!ingredients.ContainsKey(name))
            {
                ingredients[name] = new Ingredient { Name = name, Unit = unit };
                db.Ingredients.Add(ingredients[name]);
            }
        }
        Add("Farfalle pasta", "g"); Add("Basil", "cups"); Add("Parmesan", "cup"); Add("Olive oil", "tbsp");
        Add("Garlic", "cloves"); Add("Cherry tomatoes", "cups"); Add("Salt & pepper", "pinch"); Add("Brioche", "slices");
        Add("Eggs", "whole"); Add("Milk", "cup"); Add("Blueberries", "cup"); Add("Banana", "whole");
        Add("Maple syrup", "tbsp"); Add("Mixed greens", "cups"); Add("Chickpeas", "cup"); Add("Avocado", "whole");
        Add("Sweet potato", "whole"); Add("Lemon", "whole"); Add("Quinoa", "cup"); Add("Chicken thighs", "g");
        Add("Smoked paprika", "tsp"); Add("Butter", "tbsp"); Add("Cucumber", "whole"); Add("Red onion", "whole");
        Add("Corn tortillas", "whole"); Add("Lime", "whole"); Add("Cilantro", "cup"); Add("Ground cumin", "tsp");
        Add("Flour", "cups"); Add("Baking powder", "tsp"); Add("Sugar", "cup"); Add("Raspberries", "cup");
        Add("Crushed tomatoes", "g"); Add("Vegetable broth", "cups"); Add("Heavy cream", "cup");
        Add("Brown sugar", "cup"); Add("Chocolate chips", "cups"); Add("Vanilla extract", "tsp");
        Add("Pizza dough", "g"); Add("Fresh mozzarella", "g");

        // Builds one recipe with its ingredient and category links.
        Recipe Make(ApplicationUser author, string title, string description, string image, int prep, int cook, int servings,
                    string[] cats, (string name, decimal qty, string? notes)[] items, string steps, int daysAgo)
        {
            var recipe = new Recipe
            {
                Title = title, Description = description, ImageUrl = image, PrepTime = prep, CookTime = cook,
                Servings = servings, UserId = author.Id, Instructions = steps, CreatedDate = DateTime.Now.AddDays(-daysAgo)
            };
            foreach (var c in cats) recipe.RecipeCategories.Add(new RecipeCategory { Category = categories[c] });
            foreach (var (name, qty, notes) in items)
                recipe.RecipeIngredients.Add(new RecipeIngredient { Ingredient = ingredients[name], Quantity = qty, Notes = notes });
            return recipe;
        }

        var pesto = Make(maya, "Basil pesto pasta",
            "Bright basil, tender pasta and sweet cherry tomatoes. An easy, feel-good dinner that brings everyone to the table.",
            "/images/food/pasta.jpg", 10, 15, 4, new[] { "Dinner", "Vegetarian" },
            new[] { ("Farfalle pasta", 320m, (string?)null), ("Basil", 2m, "fresh leaves"), ("Parmesan", 0.33m, "grated"),
                    ("Olive oil", 3m, "extra virgin"), ("Garlic", 2m, "peeled"), ("Cherry tomatoes", 1m, "halved"), ("Salt & pepper", 1m, "to taste") },
            "Cook the pasta: Bring a large pot of salted water to a boil. Cook the farfalle until al dente, then save a little pasta water and drain.\n" +
            "Make the pesto: Blend the basil, Parmesan, garlic and olive oil until smooth. Season with salt and pepper.\n" +
            "Bring it all together: Toss the warm pasta with the pesto and a splash of pasta water. Fold in the tomatoes and serve with extra Parmesan.", 1);

        var green = Make(alex, "The everyday green bowl",
            "Crunchy greens, crispy chickpeas and creamy avocado with a squeeze of lemon. Lunch that keeps you going.",
            "/images/food/salad.jpg", 15, 5, 2, new[] { "Lunch", "Vegetarian" },
            new[] { ("Mixed greens", 4m, (string?)null), ("Chickpeas", 1m, "rinsed"), ("Avocado", 1m, "sliced"), ("Cherry tomatoes", 1m, "halved"),
                    ("Cucumber", 1m, "diced"), ("Lemon", 1m, "juiced"), ("Olive oil", 2m, (string?)null) },
            "Crisp the chickpeas: Pat the chickpeas dry and toast them in a pan with a little olive oil until golden.\n" +
            "Build the bowl: Pile the greens into bowls and top with tomatoes, cucumber and avocado.\n" +
            "Dress and serve: Whisk the lemon juice with olive oil, pour it over and finish with the warm chickpeas.", 2);

        var toast = Make(jordan, "Blueberry French toast",
            "Thick brioche soaked in vanilla custard, fried golden and piled with blueberries, banana and maple syrup.",
            "/images/food/toast.jpg", 10, 10, 2, new[] { "Breakfast" },
            new[] { ("Brioche", 4m, "thick slices"), ("Eggs", 2m, (string?)null), ("Milk", 0.5m, (string?)null), ("Butter", 1m, "for the pan"),
                    ("Blueberries", 1m, (string?)null), ("Banana", 1m, "sliced"), ("Maple syrup", 2m, (string?)null) },
            "Make the custard: Whisk the eggs and milk together in a shallow dish.\n" +
            "Fry the toast: Dip each slice in the custard and fry in butter for two minutes a side until golden.\n" +
            "Stack and top: Stack the toast and finish with blueberries, banana and a drizzle of maple syrup.", 3);

        var harvest = Make(maya, "Roasted harvest bowl",
            "Smoky roasted chicken over quinoa with sweet potato, crunchy cucumber and a bright lemon dressing.",
            "/images/food/bowl.jpg", 15, 20, 2, new[] { "Lunch", "Dinner" },
            new[] { ("Chicken thighs", 400m, "boneless"), ("Smoked paprika", 2m, (string?)null), ("Quinoa", 1m, "rinsed"), ("Sweet potato", 1m, "cubed"),
                    ("Cucumber", 1m, "diced"), ("Lemon", 1m, "juiced"), ("Olive oil", 2m, (string?)null) },
            "Roast: Toss the chicken and sweet potato with paprika and olive oil and roast at 425°F for 20 minutes.\n" +
            "Cook the quinoa: Simmer the quinoa in two cups of water for 15 minutes, then fluff with a fork.\n" +
            "Assemble: Divide the quinoa into bowls, top with chicken, sweet potato and cucumber, and drizzle with lemon.", 4);

        var quinoa = Make(alex, "Lemony quinoa bowl",
            "A light, zesty bowl of quinoa, greens and avocado. Ready in twenty minutes and great for meal prep.",
            "/images/food/soup.jpg", 10, 15, 2, new[] { "Lunch", "Vegetarian" },
            new[] { ("Quinoa", 1m, (string?)null), ("Avocado", 1m, (string?)null), ("Mixed greens", 2m, (string?)null), ("Lemon", 1m, "zest and juice"),
                    ("Red onion", 0.5m, "thinly sliced"), ("Olive oil", 2m, (string?)null) },
            "Cook the quinoa: Simmer the quinoa until tender and let it cool slightly.\n" +
            "Make the dressing: Whisk lemon zest, lemon juice and olive oil with a pinch of salt.\n" +
            "Toss and serve: Toss everything together and top with sliced avocado.", 5);

        var shakshuka = Make(jordan, "Smoky tomato eggs",
            "Eggs gently cooked in a smoky tomato and garlic sauce. Breakfast, lunch or dinner, it always works.",
            "", 5, 20, 2, new[] { "Breakfast", "Vegetarian" },
            new[] { ("Eggs", 4m, (string?)null), ("Cherry tomatoes", 3m, (string?)null), ("Garlic", 3m, "sliced"),
                    ("Smoked paprika", 1m, (string?)null), ("Olive oil", 2m, (string?)null), ("Red onion", 1m, "diced") },
            "Build the sauce: Soften the onion and garlic in olive oil, add paprika and tomatoes and simmer for ten minutes.\n" +
            "Add the eggs: Make four wells in the sauce, crack in the eggs and cover until the whites set.\n" +
            "Serve: Finish with black pepper and eat straight from the pan with toast.", 6);

        // More demo meals. Photos are from Unsplash (free to use under the Unsplash License):
        //   tacos.jpg photo-1633243279656-0157b0b3cdd8, pancakes.jpg photo-1612182062633-9ff3b3598e96,
        //   tomato-soup.jpg photo-1620791144170-8a443bf37a33, cookies.jpg photo-1499636136210-6f4ee915583e,
        //   pizza.jpg photo-1574071318508-1cdbab80d002
        var tacos = Make(alex, "Street-style chicken tacos",
            "Smoky, cumin-spiced chicken in warm corn tortillas with avocado, red onion and plenty of lime.",
            "/images/food/tacos.jpg", 15, 15, 4, new[] { "Dinner" },
            new[] { ("Chicken thighs", 500m, "boneless"), ("Ground cumin", 2m, (string?)null), ("Smoked paprika", 1m, (string?)null),
                    ("Corn tortillas", 8m, "warmed"), ("Avocado", 1m, "sliced"), ("Red onion", 0.5m, "finely diced"),
                    ("Cilantro", 0.5m, "chopped"), ("Lime", 2m, "cut into wedges") },
            "Season the chicken: Toss the chicken with cumin, paprika, salt and a squeeze of lime.\n" +
            "Cook: Sear the chicken in a hot pan for 6 to 7 minutes a side, then rest it and slice thinly.\n" +
            "Build the tacos: Pile the chicken into warm tortillas and top with avocado, onion, cilantro and more lime.", 7);

        var pancakes = Make(jordan, "Fluffy berry pancakes",
            "Tall, soft pancakes stacked with fresh raspberries and blueberries and a drizzle of maple syrup.",
            "/images/food/pancakes.jpg", 10, 15, 4, new[] { "Breakfast", "Vegetarian" },
            new[] { ("Flour", 1.5m, (string?)null), ("Baking powder", 2m, (string?)null), ("Sugar", 0.25m, (string?)null),
                    ("Milk", 1.25m, (string?)null), ("Eggs", 1m, (string?)null), ("Butter", 3m, "melted"),
                    ("Raspberries", 0.5m, (string?)null), ("Blueberries", 0.5m, (string?)null), ("Maple syrup", 3m, "to serve") },
            "Mix: Whisk the dry ingredients in one bowl and the milk, egg and melted butter in another, then stir together until just combined.\n" +
            "Cook: Pour quarter-cup scoops onto a buttered pan and flip when bubbles form, about 2 minutes a side.\n" +
            "Serve: Stack the pancakes and top with berries and maple syrup.", 8);

        var soup = Make(maya, "Creamy tomato soup",
            "A silky, comforting tomato soup with garlic, basil and a swirl of cream. Perfect with grilled cheese.",
            "/images/food/tomato-soup.jpg", 10, 25, 4, new[] { "Lunch", "Vegetarian" },
            new[] { ("Crushed tomatoes", 800m, (string?)null), ("Red onion", 1m, "chopped"), ("Garlic", 3m, "minced"),
                    ("Vegetable broth", 2m, (string?)null), ("Heavy cream", 0.5m, (string?)null), ("Olive oil", 2m, (string?)null),
                    ("Basil", 0.25m, "to garnish") },
            "Soften: Cook the onion and garlic in olive oil over medium heat until soft, about 8 minutes.\n" +
            "Simmer: Add the tomatoes and broth and simmer for 15 minutes.\n" +
            "Blend and finish: Blend until smooth, stir in the cream and season. Top with basil.", 9);

        var cookies = Make(jordan, "Brown butter chocolate chip cookies",
            "Crisp edges, chewy middles and big pools of melted chocolate. Browning the butter adds a toasty, nutty flavor.",
            "/images/food/cookies.jpg", 20, 12, 18, new[] { "Dessert", "Vegetarian" },
            new[] { ("Butter", 10m, "browned and cooled"), ("Brown sugar", 1m, (string?)null), ("Sugar", 0.5m, (string?)null),
                    ("Eggs", 2m, (string?)null), ("Vanilla extract", 2m, (string?)null), ("Flour", 2.25m, (string?)null),
                    ("Baking powder", 1m, (string?)null), ("Chocolate chips", 1.5m, "or chopped chocolate") },
            "Brown the butter: Melt the butter and keep cooking until it smells nutty and turns golden, then let it cool.\n" +
            "Make the dough: Beat the butter with both sugars, then add the eggs and vanilla. Fold in the flour, baking powder and chocolate.\n" +
            "Bake: Scoop onto a lined tray and bake at 350°F for 11 to 12 minutes, until the edges are golden.", 10);

        var pizza = Make(maya, "Margherita pizza",
            "The classic: a blistered crust, bright tomato sauce, melted mozzarella and fresh basil.",
            "/images/food/pizza.jpg", 20, 10, 2, new[] { "Dinner", "Vegetarian" },
            new[] { ("Pizza dough", 300m, "room temperature"), ("Crushed tomatoes", 150m, (string?)null), ("Fresh mozzarella", 125m, "torn"),
                    ("Basil", 0.25m, "fresh leaves"), ("Olive oil", 1m, (string?)null), ("Garlic", 1m, "grated") },
            "Heat the oven: Heat the oven and a baking tray as hot as it goes, at least 475°F.\n" +
            "Top: Stretch the dough, spread the tomatoes mixed with garlic and a pinch of salt, and add the mozzarella.\n" +
            "Bake: Bake for 8 to 10 minutes until blistered, then finish with basil and olive oil.", 11);

        // Only add recipes whose titles aren't already in the database.
        var existingTitles = await db.Recipes.Select(r => r.Title).ToListAsync();
        foreach (var recipe in new[] { pesto, green, toast, harvest, quinoa, shakshuka, tacos, pancakes, soup, cookies, pizza })
        {
            if (!existingTitles.Contains(recipe.Title))
            {
                db.Recipes.Add(recipe);
            }
        }
        await db.SaveChangesAsync();

        if (firstRun)
        {
            // A few starting favorites so the profile page has something in it.
            db.UserFavorites.AddRange(
                new UserFavorite { UserId = maya.Id, RecipeId = green.RecipeId },
                new UserFavorite { UserId = maya.Id, RecipeId = toast.RecipeId },
                new UserFavorite { UserId = alex.Id, RecipeId = pesto.RecipeId });
            await db.SaveChangesAsync();
        }
    }

    /// <summary>
    /// Finds a user by email, or creates them with the demo password and the given role.
    /// </summary>
    /// <param name="userManager">Identity's user manager.</param>
    /// <param name="email">The account's email, also used as the user name.</param>
    /// <param name="displayName">The name shown in the app.</param>
    /// <param name="bio">A short profile line.</param>
    /// <param name="role">The role to put the user in.</param>
    /// <returns>The existing or newly created user.</returns>
    private static async Task<ApplicationUser> EnsureUserAsync(UserManager<ApplicationUser> userManager,
        string email, string displayName, string bio, string role)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user == null)
        {
            user = new ApplicationUser { UserName = email, Email = email, EmailConfirmed = true, DisplayName = displayName, Bio = bio };
            var result = await userManager.CreateAsync(user, DemoPassword);
            if (!result.Succeeded)
            {
                throw new InvalidOperationException("Could not create demo user " + email + ": " +
                    string.Join(", ", result.Errors.Select(e => e.Description)));
            }
        }
        if (!await userManager.IsInRoleAsync(user, role))
        {
            await userManager.AddToRoleAsync(user, role);
        }
        return user;
    }
}
