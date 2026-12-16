using Core.Coloring;
using SkiaSharp;

namespace Core.Generators.Mandelbrot;

public sealed record MandelbrotOptions
{
    public int Width { get; init; } = 1024;
    public int Height { get; init; } = 1024;
    public int MaxIterations { get; init; } = 500;
    public double Zoom { get; init; } = 1.0;
    public double CenterX { get; init; } = 0.0;
    public double CenterY { get; init; } = 0.0;
    public int ColorCycles { get; init; } = 8;
    public IReadOnlyList<SKColor> Colors { get; init; } = ColorPalettesCatalog.All["fire"];
}