using SkiaSharp;

namespace Core.Coloring;

public static class ColorPaletteSampler
{
    public static SKColor Sample(
        IReadOnlyList<SKColor> colors,
        double position,
        PaletteMapping mapping)
    {
        ArgumentNullException.ThrowIfNull(colors);

        if (!double.IsFinite(position))
            throw new ArgumentOutOfRangeException(nameof(position));
        if (colors.Count == 0)
            throw new ArgumentException("Palette cannot be empty.");
        if (colors.Count == 1)
            return colors[0];

        double scaledPosition;

        if (mapping == PaletteMapping.Repeat)
        {
            position -= Math.Floor(position);
            scaledPosition = position * colors.Count;
        }
        else
        {
            position = Math.Clamp(position, 0.0, 1.0);
            scaledPosition = position * (colors.Count - 1);
        }

        var index = (int)scaledPosition;
        var nextIndex = mapping == PaletteMapping.Repeat
            ? (index + 1) % colors.Count
            : Math.Min(index + 1, colors.Count - 1);

        var amount = (float)(scaledPosition - index);

        return Interpolate(
            colors[index],
            colors[nextIndex],
            amount);
    }

    private static SKColor Interpolate(
        SKColor from,
        SKColor to,
        float amount)
    {
        return new SKColor(
            Lerp(from.Red, to.Red, amount),
            Lerp(from.Green, to.Green, amount),
            Lerp(from.Blue, to.Blue, amount));
    }

    private static byte Lerp(byte from, byte to, float amount)
    {
        return (byte)Math.Clamp(
            (int)MathF.Round(from + (to - from) * amount),
            0,
            255);
    }
}