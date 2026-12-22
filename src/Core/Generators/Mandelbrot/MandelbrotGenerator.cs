using System.Diagnostics;
using System.Runtime.InteropServices;
using Core.Abstractions;
using Core.Coloring;
using Core.Extensions;
using SkiaSharp;

namespace Core.Generators.Mandelbrot;

public class MandelbrotGenerator : IArtGenerator<MandelbrotOptions>
{
    public const int MinWidth = 1;
    public const int MaxWidth = 4096;

    public const int MinHeight = 1;
    public const int MaxHeight = 4096;

    public const int MinIterations = 1;
    public const int MaxIterations = 10_000;

    public const double MinZoom = 0.01;
    public const double MaxZoom = 1_000;

    public const double MinCenter = -1000.0;
    public const double MaxCenter = 1000.0;

    public const int MinColorCycles = 1;
    public const int MaxColorCycles = 100;

    private const double EscapeRadiusSquared = 4.0;

    private const double InverseLog2 = 1.4426950408889634;

    public void Draw(SKCanvas canvas, MandelbrotOptions options, GenerationContext context)
    {
        var stopWatch = Stopwatch.StartNew();


        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(context);
        Validate(options);

        var info = new SKImageInfo(options.Width, options.Height, SKColorType.Rgba8888, SKAlphaType.Opaque);
        using var bitmap = new SKBitmap(info);

        var pixelsPointer = bitmap.GetPixels();
        if (pixelsPointer == IntPtr.Zero)
            throw new InvalidOperationException("Failed to allocate bitmap memory.");

        var rowLength = bitmap.RowBytes;
        var rowBuffer = new byte[rowLength];
        var pixelScale = 3.0 / options.Zoom / options.Height;
        var halfWidth = options.Width / 2.0;
        var halfHeight = options.Height / 2.0;
        var rowsToCalculate = options.CenterY == 0
            ? (options.Height + 1) / 2
            : options.Height;

        
        for (int y = 0; y < rowsToCalculate; y++)
        {
            var cy = options.CenterY + (halfHeight - y - 0.5) * pixelScale;
        
            for (var x = 0; x < options.Width; x++)
            {
                if ((x & 512) == 0)
                    context.CancellationToken.ThrowIfCancellationRequested();
        
                var cx = options.CenterX + (x + 0.5 - halfWidth) * pixelScale;
                CalculatePixel(rowBuffer, x, cx, cy, options);
            }
        
            var rowPointer = IntPtr.Add(pixelsPointer, y * bitmap.RowBytes);
            Marshal.Copy(rowBuffer, 0, rowPointer, rowBuffer.Length);
        
            if (options.CenterY == 0)
            {
                var mirroredY = options.Height - 1 - y;
        
                if (mirroredY != y)
                {
                    var mirroredPointer = IntPtr.Add(
                        pixelsPointer,
                        mirroredY * bitmap.RowBytes);
        
                    Marshal.Copy(rowBuffer, 0, mirroredPointer, rowLength);
                }
            }
        }

        context.CancellationToken.ThrowIfCancellationRequested();
        canvas.DrawBitmap(bitmap, new SKPoint(0, 0), new SKSamplingOptions());

        stopWatch.Stop();
        Console.WriteLine($"Mandelbrot.Draw: {stopWatch.ElapsedMilliseconds} ms");
    }

    private static void CalculatePixel(
        byte[] rowBuffer,
        int x,
        double cx,
        double cy,
        MandelbrotOptions options)
    {
        if (IsInMainCardioidOrPeriod2Bulb(cx, cy))
        {
            WriteColor(rowBuffer, x * 4, SKColors.Black);
            return;
        }

        var zx = 0.0;
        var zy = 0.0;

        var iteration = 0;

        var zxSquared = 0.0;
        var zySquared = 0.0;

        while (zxSquared + zySquared <= EscapeRadiusSquared &&
               iteration < options.MaxIterations)
        {
            var newZx = zxSquared - zySquared + cx;
            var newZy = 2.0 * zx * zy + cy;

            zx = newZx;
            zy = newZy;

            zxSquared = zx * zx;
            zySquared = zy * zy;

            iteration++;
        }

        var magnitudeSquared = zxSquared + zySquared;

        var offset = x * 4;
        
        if (magnitudeSquared <= EscapeRadiusSquared)
        {
            WriteColor(rowBuffer, offset, SKColors.Black);
            return;
        }

        var logMagnitude = 0.5 * Math.Log(magnitudeSquared);

        var smoothIterations =
            iteration + 1.0
            - Math.Log(logMagnitude) * InverseLog2;

        var color = GetColor(smoothIterations, options.MaxIterations, options.ColorCycles, options.Colors);
        WriteColor(rowBuffer, offset, color);
    }

    private static bool IsInMainCardioidOrPeriod2Bulb(double x, double y)
    {
        var xMinusQuarter = x - 0.25;
        var ySquared = y * y;

        var q = xMinusQuarter * xMinusQuarter + ySquared;

        if (q * (q + xMinusQuarter) <= 0.25 * ySquared)
            return true;

        var xPlusOne = x + 1.0;

        return xPlusOne * xPlusOne + ySquared <= 0.0625;
    }

    private static SKColor GetColor(
        double smoothIterations, 
        int maxIterations, 
        int colorCycles,
        IReadOnlyList<SKColor> palette)
    {
        var position = smoothIterations / maxIterations * colorCycles;
        
        return ColorPaletteSampler.Sample(palette, position, PaletteMapping.Repeat);
    }

    private static void WriteColor(
        byte[] pixels,
        int offset,
        SKColor color)
    {
        pixels[offset] = color.Red;
        pixels[offset + 1] = color.Green;
        pixels[offset + 2] = color.Blue;
        pixels[offset + 3] = 255;
    }

    private static void Validate(MandelbrotOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (options.Width < MinWidth || options.Width > MaxWidth)
        {
            throw new ArgumentOutOfRangeException(nameof(options.Width), options.Width,
                $"Width must be between {MinWidth} and {MaxWidth}.");
        }

        if (options.Height < MinHeight || options.Height > MaxHeight)
        {
            throw new ArgumentOutOfRangeException(nameof(options.Height), options.Height,
                $"Height must be between {MinHeight} and {MaxHeight}.");
        }

        if (options.MaxIterations < MinIterations || options.MaxIterations > MaxIterations)
        {
            throw new ArgumentOutOfRangeException(nameof(options.MaxIterations), options.MaxIterations,
                $"Max iterations must be between {MinIterations} and {MaxIterations}.");
        }

        if (!double.IsFinite(options.Zoom) || options.Zoom < MinZoom || options.Zoom > MaxZoom)
        {
            throw new ArgumentOutOfRangeException(nameof(options.Zoom), options.Zoom,
                $"Zoom must be between {MinZoom} and {MaxZoom}.");
        }

        if (!double.IsFinite(options.CenterX) || options.CenterX < MinCenter || options.CenterX > MaxCenter)
        {
            throw new ArgumentOutOfRangeException(nameof(options.CenterX), options.CenterX,
                $"Center X must be between {MinCenter} and {MaxCenter}.");
        }

        if (!double.IsFinite(options.CenterY) || options.CenterY < MinCenter || options.CenterY > MaxCenter)
        {
            throw new ArgumentOutOfRangeException(nameof(options.CenterY), options.CenterY,
                $"Center Y must be between {MinCenter} and {MaxCenter}.");
        }

        if (!double.IsFinite(options.ColorCycles) ||
            options.ColorCycles < MinColorCycles ||
            options.ColorCycles > MaxColorCycles)
        {
            throw new ArgumentOutOfRangeException(nameof(options.ColorCycles), options.ColorCycles,
                $"Color cycles must be between {MinColorCycles} and {MaxColorCycles}.");
        }
        
        if (options.Colors.Count == 0)
            throw new ArgumentException($"{nameof(options.Colors)} must not be empty.", nameof(options.Colors));
    }

    public static MandelbrotOptions RandomizeOptions(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        return new MandelbrotOptions
        {
            Width = 512,
            Height = 512,
            MaxIterations = random.Next(MinIterations, MaxIterations + 1),
            Zoom = random.NextDouble(MinZoom, MaxZoom),
            CenterX = 0,
            CenterY = 0,
            ColorCycles = random.Next(MinColorCycles, MaxColorCycles),
            Colors = ColorPalettesCatalog.GetRandomRequired(random)
        };
    }
}
