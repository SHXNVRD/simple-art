using Core.Generators.Mandelbrot;
using SkiaSharp;

namespace Client.Pages.Mandelbrot;

public sealed class MandelbrotSettings
{
    public MandelbrotSettings() : this(new MandelbrotOptions())
    {
    }

    public MandelbrotSettings(MandelbrotOptions options)
    {
        Width = options.Width;
        Height = options.Height;
        MaxIterations = options.MaxIterations;
        Zoom = options.Zoom;
        CenterX = options.CenterX;
        CenterY = options.CenterY;
        ColorCycles = options.ColorCycles;
        Colors = options.Colors;
    }

    public int Width { get; set; }

    public int Height { get; set; }

    public int MaxIterations { get; set; }

    public double Zoom { get; set; }

    public double CenterX { get; set; }

    public double CenterY { get; set; }

    public int ColorCycles { get; set; }

    public IReadOnlyList<SKColor> Colors { get; set; }
}
