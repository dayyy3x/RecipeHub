using Microsoft.AspNetCore.Html;

namespace RecipeHub.Helpers;

/// <summary>
/// Small inline SVG icons used across the views. The shapes are from the Lucide icon
/// set (ISC license, https://lucide.dev), drawn with the current text color.
/// </summary>
public static class Icons
{
    // Inner SVG markup for each icon, keyed by name.
    private static readonly Dictionary<string, string> Paths = new()
    {
        ["bookmark"] = "<path d=\"m19 21-7-4-7 4V5a2 2 0 0 1 2-2h10a2 2 0 0 1 2 2v16z\"/>",
        ["clock"] = "<circle cx=\"12\" cy=\"12\" r=\"10\"/><polyline points=\"12 6 12 12 16 14\"/>",
        ["pencil"] = "<path d=\"M17 3a2.85 2.83 0 1 1 4 4L7.5 20.5 2 22l1.5-5.5Z\"/>",
        ["trash"] = "<path d=\"M3 6h18\"/><path d=\"M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6\"/><path d=\"M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2\"/>",
        ["plus"] = "<path d=\"M5 12h14\"/><path d=\"M12 5v14\"/>",
        ["x"] = "<path d=\"M18 6 6 18\"/><path d=\"m6 6 12 12\"/>",
        ["search"] = "<circle cx=\"11\" cy=\"11\" r=\"8\"/><path d=\"m21 21-4.3-4.3\"/>",
        ["check"] = "<path d=\"M20 6 9 17l-5-5\"/>",
        ["arrow-right"] = "<path d=\"M5 12h14\"/><path d=\"m12 5 7 7-7 7\"/>",
        ["arrow-up-right"] = "<path d=\"M7 7h10v10\"/><path d=\"M7 17 17 7\"/>",
        ["pot"] = "<path d=\"M2 12h20\"/><path d=\"M20 12v8a2 2 0 0 1-2 2H6a2 2 0 0 1-2-2v-8\"/><path d=\"m4 8 16-4\"/><path d=\"m8.86 6.78-.45-1.81a2 2 0 0 1 1.45-2.43l1.94-.48a2 2 0 0 1 2.43 1.46l.45 1.8\"/>",
        ["menu"] = "<path d=\"M4 6h16\"/><path d=\"M4 12h16\"/><path d=\"M4 18h16\"/>",
    };

    /// <summary>
    /// Returns an inline SVG icon that screen readers skip (the button or link
    /// around it should have its own text or aria-label).
    /// </summary>
    /// <param name="name">The icon name, for example "clock" or "trash".</param>
    /// <param name="size">Width and height in pixels.</param>
    /// <returns>The SVG markup, or an empty string for an unknown name.</returns>
    public static HtmlString Get(string name, int size = 18)
    {
        if (!Paths.TryGetValue(name, out var inner))
        {
            return HtmlString.Empty;
        }
        return new HtmlString(
            $"<svg class=\"rh-icon\" width=\"{size}\" height=\"{size}\" viewBox=\"0 0 24 24\" fill=\"none\" stroke=\"currentColor\" " +
            $"stroke-width=\"1.8\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\" focusable=\"false\">{inner}</svg>");
    }
}
