# RecipeHub

A community recipe-sharing web app built with **ASP.NET Core MVC** for CSCI 3110 (Fall 2026).
Visitors can browse and search recipes, members can share their own recipes and save favorites,
and admins keep the shared ingredient and category lists clean.

**Team:** David Williams · Daniel Macharia

---

## Features

| Feature | Who can use it | Story flow |
| --- | --- | --- |
| Browse every recipe on the home page and Explore page | Everyone | F01 |
| Live search by name, category or ingredient (AJAX) | Everyone | F02 |
| Recipe details with ingredients, times, servings and steps | Everyone | F03 |
| Register, log in, log out | Visitors / members | F04, F05 |
| Create a recipe with dynamic ingredient rows (AJAX) | Members | F06 |
| Edit or delete your own recipes | Recipe author | F07, F08 |
| Save or remove favorites with one click (AJAX) | Members | F09 |
| My kitchen: My Recipes and My Favorites tabs | Members | F10 |
| Manage ingredients and categories (create, read, update, delete) | Admins | F11, F12 |
| See and remove any recipe | Admins | F13 |

## Technologies

- ASP.NET Core MVC (.NET 8), C#
- Entity Framework Core 8 with SQL Server (code-first migrations)
- ASP.NET Core Identity with **User** and **Admin** roles
- Web API controllers (JSON, GET / POST / PUT / DELETE)
- Razor views, Bootstrap 5, custom "Midnight Mise" theme (`wwwroot/css/site.css`)
- Vanilla JavaScript with `fetch` for the AJAX features

## Running it

1. Install the [.NET 8 SDK](https://dotnet.microsoft.com/download) (or newer) and SQL Server LocalDB
   (included with Visual Studio's "ASP.NET and web development" workload).
2. Clone the repo and open `RecipeHub.sln` in Visual Studio 2022, or use a terminal:
   ```
   cd RecipeHub
   dotnet run
   ```
3. On first run the app creates the `RecipeHub` database, applies the migrations and adds demo data.
   The connection string is in `RecipeHub/appsettings.json`.

### Demo accounts (local development only)

| Email | Password | Role |
| --- | --- | --- |
| admin@recipehub.test | Recipe123! | Admin |
| maya@recipehub.test | Recipe123! | User |
| alex@recipehub.test | Recipe123! | User |
| jordan@recipehub.test | Recipe123! | User |

## Data model

Seven entities with three many-to-many relationships:

```
Ingredient ──< RecipeIngredient >── Recipe ──< RecipeCategory >── Category
                (Quantity, Notes)     │
                                      ├── UserId (author) ── ApplicationUser
                                      └──< UserFavorite >── ApplicationUser
                                             (SavedDate)
```

- **RecipeIngredient**, **RecipeCategory** and **UserFavorite** use composite keys (see `Data/ApplicationDbContext.cs`).
- Validation: data annotations on the models and view models, plus server-side rules in the controllers
  (no duplicate names, at least one ingredient and category, author-only edits, no deleting items in use).

## Project structure

```
RecipeHub/
├── Areas/Admin/          Admin controllers and views (Admin role only)
├── Controllers/          MVC controllers
│   └── Api/              REST API controllers
├── Data/                 ApplicationDbContext and seed data
├── Helpers/              Inline SVG icon helper
├── Migrations/           EF Core migrations
├── Models/               Entities
├── Services/             Repository interfaces and EF Core implementations
├── ViewModels/           Form and page view models
├── Views/                Razor views and shared partials
└── wwwroot/              CSS, JavaScript, fonts and images
```

Controllers never use the database directly. They depend on repository interfaces
(`IRecipeRepository`, `IIngredientRepository`, `ICategoryRepository`, `IFavoriteRepository`,
`IRecipeSearchService`) registered in `Program.cs` with dependency injection.

## REST API

| Method | Endpoint | Description | Access |
| --- | --- | --- | --- |
| GET | `/api/recipes` | All recipes | Everyone |
| GET | `/api/recipes/{id}` | One recipe with ingredients and categories | Everyone |
| POST | `/api/recipes` | Create a recipe | Logged in |
| PUT | `/api/recipes/{id}` | Update a recipe | Author |
| DELETE | `/api/recipes/{id}` | Delete a recipe | Author or admin |
| GET | `/api/ingredients`, `/api/ingredients/{id}` | List / one ingredient | Everyone |
| POST, PUT, DELETE | `/api/ingredients[/{id}]` | Create / update / delete (409 if in use) | Admin |
| GET | `/api/categories`, `/api/categories/{id}` | List / one category | Everyone |
| POST, PUT, DELETE | `/api/categories[/{id}]` | Create / update / delete (409 if in use) | Admin |
| GET | `/api/favorites` | My saved recipes | Logged in |
| POST | `/api/favorites` | Save a recipe (`{ "recipeId": 5 }`) | Logged in |
| DELETE | `/api/favorites/{recipeId}` | Remove a favorite | Logged in |

Write requests need the anti-forgery token in a `RequestVerificationToken` header (the layout puts it
in a `<meta>` tag). Errors use standard status codes: 400, 401, 403, 404 and 409.

## AJAX features

1. **Dynamic ingredient rows** (`wwwroot/js/recipe-form.js`): add and remove rows on the recipe form
   without a reload. Rows renumber so model binding still works, and at least one row always stays.
2. **Live search** (`wwwroot/js/search.js`): typing or changing a filter calls `GET /recipe/search`
   and swaps in the results grid. Filters stay in the URL; loading, empty and error/retry states included.
3. **Favorites toggle** (`wwwroot/js/favorite.js`): `POST /favorite/toggle/{id}` returns JSON and the
   bookmark updates in place. Visitors get a login link that brings them back to the same page.

## Accessibility (WCAG 2.1 AA)

- Every form field has a `<label>`; validation errors appear next to their field.
- Recipe photos have alt text; decorative images use empty alt text.
- Theme colors meet 4.5:1 contrast for text.
- Everything works with the keyboard, with a visible focus outline.
- "Skip to content" link at the top of every page.
- AJAX updates (search results, favorites, ingredient rows) are announced with `aria-live` regions.
- Profile tabs follow the ARIA tabs pattern (arrow keys switch tabs).
- The mobile menu button uses `aria-expanded` and closes with Escape.
- Animations are turned off for users who ask for reduced motion.

## Credits

- Food photos: [Unsplash](https://unsplash.com) (pasta, salad, bowl, toast and quinoa bowl images, used under the Unsplash License).
- Font: [Instrument Sans](https://fonts.google.com/specimen/Instrument+Sans), SIL Open Font License (`wwwroot/fonts/InstrumentSans-OFL.txt`).
- Icons: [Lucide](https://lucide.dev), ISC License.
- [Bootstrap 5](https://getbootstrap.com), [jQuery](https://jquery.com) and jQuery Validation, MIT License.
