using SkiaSharp;

namespace Client.Helpers;

public static class ColorHelpers
{
    public static string ToHex(SKColor color)
        => $"#{color.Red:X2}{color.Green:X2}{color.Blue:X2}";

    public static SKColor ParseColor(string? hex, SKColor fallback)
    {
        if (string.IsNullOrWhiteSpace(hex))
            return fallback;

        hex = hex.Trim();

        if (hex.StartsWith('#'))
            hex = hex[1..];

        if (hex.Length != 6)
            return fallback;

        try
        {
            return new SKColor(
                Convert.ToByte(hex[0..2], 16),
                Convert.ToByte(hex[2..4], 16),
                Convert.ToByte(hex[4..6], 16));
        }
        catch (FormatException)
        {
            return fallback;
        }
    }
}
