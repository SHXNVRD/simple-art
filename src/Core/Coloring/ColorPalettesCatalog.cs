using SkiaSharp;

namespace Core.Coloring;

public static class ColorPalettesCatalog
{
    public static IReadOnlyDictionary<string, IReadOnlyList<SKColor>> All { get; } =
        new Dictionary<string, IReadOnlyList<SKColor>>
        {
            ["fire"] =
            [
                new(0, 0, 0),
                new(85, 8, 12),
                new(180, 25, 4),
                new(245, 90, 8),
                new(255, 190, 35),
                new(255, 245, 190),
            ],

            ["ocean"] =
            [
                new(2, 8, 35),
                new(0, 50, 105),
                new(0, 130, 170),
                new(35, 205, 195),
                new(190, 245, 225),
                new(255, 255, 255),
            ],

            ["violet"] =
            [
                new(12, 4, 35),
                new(65, 20, 125),
                new(135, 35, 175),
                new(220, 75, 185),
                new(255, 180, 220),
                new(255, 245, 255),
            ],

            ["monochrome"] =
            [
                new(0, 0, 0),
                new(45, 45, 45),
                new(105, 105, 105),
                new(175, 175, 175),
                new(255, 255, 255),
            ],
        };

    public static IReadOnlyList<SKColor> GetRandomRequired(Random random)
        => All[All.Keys.ToArray()[random.Next(All.Count)]];
}