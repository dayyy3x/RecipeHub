using Microsoft.AspNetCore.Http;

namespace RecipeHub.Helpers;

/// <summary>
/// Checks, saves and deletes recipe photos that users upload.
/// Files are stored in wwwroot/uploads/recipes with a random name, so they are served
/// like any other static file (for example /uploads/recipes/3f2a....jpg).
/// </summary>
public static class ImageUploadHelper
{
    /// <summary>The site-relative folder uploaded photos are saved in.</summary>
    public const string UploadFolder = "/uploads/recipes/";

    /// <summary>Largest photo we accept: 5 MB.</summary>
    public const long MaxBytes = 5 * 1024 * 1024;

    /// <summary>File extensions we accept.</summary>
    public static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp", ".gif" };

    /// <summary>
    /// Checks that an uploaded file is a real image of an allowed type and size.
    /// The first bytes of the file are checked too, so a renamed non-image file is refused.
    /// </summary>
    /// <param name="file">The uploaded file, or null when nothing was chosen.</param>
    /// <returns>An error message to show next to the field, or null when the file is fine (or empty).</returns>
    public static string? Validate(IFormFile? file)
    {
        if (file == null || file.Length == 0)
        {
            return null; // the photo is optional
        }
        if (file.Length > MaxBytes)
        {
            return "That photo is too big. Please use one under 5 MB.";
        }
        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            return "Please upload a JPG, PNG, WEBP or GIF image.";
        }

        // Read the first 12 bytes and compare them with each image format's signature.
        var header = new byte[12];
        using (var stream = file.OpenReadStream())
        {
            var read = stream.Read(header, 0, header.Length);
            if (read < header.Length)
            {
                return "That file doesn't look like an image.";
            }
        }
        var isJpeg = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        var isPng = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
        var isGif = header[0] == 0x47 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x38;
        var isWebp = header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46
                  && header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50;
        return isJpeg || isPng || isGif || isWebp ? null : "That file doesn't look like an image.";
    }

    /// <summary>
    /// Saves an uploaded photo under wwwroot/uploads/recipes with a new random file name.
    /// Call <see cref="Validate"/> first.
    /// </summary>
    /// <param name="file">The uploaded photo.</param>
    /// <param name="webRootPath">The app's wwwroot folder (IWebHostEnvironment.WebRootPath).</param>
    /// <returns>The site-relative URL to store in Recipe.ImageUrl.</returns>
    public static async Task<string> SaveAsync(IFormFile file, string webRootPath)
    {
        var folder = Path.Combine(webRootPath, "uploads", "recipes");
        Directory.CreateDirectory(folder);

        // Never use the user's file name: a random name avoids clashes and path tricks.
        var fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName).ToLowerInvariant();
        await using (var output = new FileStream(Path.Combine(folder, fileName), FileMode.CreateNew))
        {
            await file.CopyToAsync(output);
        }
        return UploadFolder + fileName;
    }

    /// <summary>
    /// Deletes a photo from disk if it is one that was uploaded to this site.
    /// Links to other sites and the built-in demo photos are left alone.
    /// </summary>
    /// <param name="imageUrl">The recipe's ImageUrl.</param>
    /// <param name="webRootPath">The app's wwwroot folder.</param>
    public static void DeleteIfUploaded(string? imageUrl, string webRootPath)
    {
        if (string.IsNullOrEmpty(imageUrl) || !imageUrl.StartsWith(UploadFolder))
        {
            return;
        }
        var fileName = Path.GetFileName(imageUrl); // strips any folder parts, so ".." can't escape
        var path = Path.Combine(webRootPath, "uploads", "recipes", fileName);
        if (File.Exists(path))
        {
            File.Delete(path);
        }
    }
}
