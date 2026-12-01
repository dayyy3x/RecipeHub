using Microsoft.AspNetCore.Http;
using RecipeHub.Helpers;

namespace RecipeHub.Tests.Unit;

/// <summary>
/// Tests for ImageUploadHelper: which files are accepted, saving with a random name,
/// and deleting only files that were uploaded to this site.
/// </summary>
public class ImageUploadHelperTests : IDisposable
{
    // A throwaway "wwwroot" folder for each test run.
    private readonly string _webRoot = Path.Combine(Path.GetTempPath(), "rh-upload-test-" + Guid.NewGuid().ToString("N"));

    private static readonly byte[] JpegHeader = { 0xFF, 0xD8, 0xFF, 0xE0, 0, 0x10, 0x4A, 0x46, 0x49, 0x46, 0, 1 };
    private static readonly byte[] PngHeader = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0, 0, 0, 0x0D };

    /// <summary>
    /// Makes an in-memory uploaded file.
    /// </summary>
    /// <param name="name">The file name the browser would send.</param>
    /// <param name="content">The file's bytes.</param>
    /// <param name="padTo">Optional total size, to test the size limit.</param>
    /// <returns>A form file for the helper to check.</returns>
    private static IFormFile File(string name, byte[] content, long padTo = 0)
    {
        var bytes = padTo > content.Length ? content.Concat(new byte[padTo - content.Length]).ToArray() : content;
        return new FormFile(new MemoryStream(bytes), 0, bytes.Length, "Photo", name);
    }

    /// <summary>No file chosen is fine, because the photo is optional.</summary>
    [Fact]
    public void Validate_NoFile_IsOk()
    {
        Assert.Null(ImageUploadHelper.Validate(null));
    }

    /// <summary>Real JPG and PNG files are accepted.</summary>
    [Fact]
    public void Validate_RealImages_AreOk()
    {
        Assert.Null(ImageUploadHelper.Validate(File("dish.jpg", JpegHeader)));
        Assert.Null(ImageUploadHelper.Validate(File("dish.PNG", PngHeader)));
    }

    /// <summary>Other file types are refused by extension.</summary>
    [Fact]
    public void Validate_WrongExtension_IsRefused()
    {
        Assert.NotNull(ImageUploadHelper.Validate(File("notes.txt", JpegHeader)));
    }

    /// <summary>A text file renamed to .jpg is refused because its bytes aren't an image.</summary>
    [Fact]
    public void Validate_RenamedNonImage_IsRefused()
    {
        var error = ImageUploadHelper.Validate(File("sneaky.jpg", System.Text.Encoding.ASCII.GetBytes("this is not an image")));
        Assert.Equal("That file doesn't look like an image.", error);
    }

    /// <summary>Files over 5 MB are refused.</summary>
    [Fact]
    public void Validate_TooBig_IsRefused()
    {
        var error = ImageUploadHelper.Validate(File("huge.jpg", JpegHeader, ImageUploadHelper.MaxBytes + 1));
        Assert.Equal("That photo is too big. Please use one under 5 MB.", error);
    }

    /// <summary>Saving uses a random file name in /uploads/recipes and writes the bytes.</summary>
    [Fact]
    public async Task SaveAsync_WritesFileWithRandomName()
    {
        var url = await ImageUploadHelper.SaveAsync(File("My Dish.JPG", JpegHeader), _webRoot);

        Assert.StartsWith("/uploads/recipes/", url);
        Assert.EndsWith(".jpg", url);
        Assert.DoesNotContain("My Dish", url);
        var path = Path.Combine(_webRoot, "uploads", "recipes", Path.GetFileName(url));
        Assert.Equal(JpegHeader, await System.IO.File.ReadAllBytesAsync(path));
    }

    /// <summary>Deleting removes uploaded files but leaves demo photos and outside links alone.</summary>
    [Fact]
    public async Task DeleteIfUploaded_OnlyDeletesUploads()
    {
        var url = await ImageUploadHelper.SaveAsync(File("a.jpg", JpegHeader), _webRoot);
        var demo = Path.Combine(_webRoot, "images", "food", "pasta.jpg");
        Directory.CreateDirectory(Path.GetDirectoryName(demo)!);
        await System.IO.File.WriteAllBytesAsync(demo, JpegHeader);

        ImageUploadHelper.DeleteIfUploaded("/images/food/pasta.jpg", _webRoot);
        ImageUploadHelper.DeleteIfUploaded("https://example.com/a.jpg", _webRoot);
        ImageUploadHelper.DeleteIfUploaded(url, _webRoot);

        Assert.True(System.IO.File.Exists(demo));
        Assert.False(System.IO.File.Exists(Path.Combine(_webRoot, "uploads", "recipes", Path.GetFileName(url))));
    }

    /// <summary>A path that tries to climb out of the uploads folder can't delete other files.</summary>
    [Fact]
    public async Task DeleteIfUploaded_CannotEscapeUploadsFolder()
    {
        var outside = Path.Combine(_webRoot, "keep.jpg");
        Directory.CreateDirectory(_webRoot);
        await System.IO.File.WriteAllBytesAsync(outside, JpegHeader);

        ImageUploadHelper.DeleteIfUploaded("/uploads/recipes/../../keep.jpg", _webRoot);

        Assert.True(System.IO.File.Exists(outside));
    }

    /// <summary>Removes the throwaway folder after each test.</summary>
    public void Dispose()
    {
        if (Directory.Exists(_webRoot))
        {
            Directory.Delete(_webRoot, recursive: true);
        }
    }
}
