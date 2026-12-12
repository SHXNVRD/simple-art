using System.Runtime.InteropServices;
using Core.Abstractions;
using Core.Generators.Mandelbrot;
using SkiaSharp;

namespace Core.Generators.Fractals;

public class MandelbrotGenerator : IArtGenerator<MandelbrotOptions>
{
    private const double EscapeRadiusSquared = 4.0;
    
    public void Draw(SKCanvas canvas, MandelbrotOptions options, GenerationContext context)
    {
        Validate(options);

        var info = new SKImageInfo(options.Width, options.Height, SKColorType.Rgba8888, SKAlphaType.Opaque);
        using var bitmap = new SKBitmap(info);

        var pixelsPointer = bitmap.GetPixels();

        if (pixelsPointer == IntPtr.Zero)
            throw new InvalidOperationException("Failed to allocate bitmap memory.");

        var rowLength = options.Width * 4;
        var pixelScale = 3.0 / options.Zoom / options.Height;
        var halfWidth = options.Width / 2.0;
        var halfHeight = options.Height / 2.0;
        var parallelOptions = new ParallelOptions
        {
            CancellationToken = context.CancellationToken
        };

        Parallel.For(
            0,
            options.Height,
            parallelOptions,
            () => new byte[rowLength],
            (y, _, rowBuffer) =>
            {
                var cy = options.CenterY + (halfHeight - y - 0.5) * pixelScale;

                for (var x = 0; x < options.Width; x++)
                {
                    if ((x & 127) == 0)
                        context.CancellationToken.ThrowIfCancellationRequested();

                    var cx = options.CenterX + (x + 0.5 - halfWidth) * pixelScale;

                    CalculatePixel(
                        rowBuffer,
                        x,
                        cx,
                        cy,
                        options);
                }

                var rowPointer = IntPtr.Add(pixelsPointer, y * bitmap.RowBytes);
                Marshal.Copy(rowBuffer, 0, rowPointer, rowBuffer.Length);

                return rowBuffer;
            },
            _ => { });

        canvas.DrawBitmap(bitmap, new SKPoint(0, 0), new SKSamplingOptions());
    }

    private static void CalculatePixel(
        byte[] rowBuffer,
        int x,
        double cx,
        double cy,
        MandelbrotOptions options)
    {
        var zx = 0.0;
        var zy = 0.0;

        var magnitudeSquared = 0.0;
        var iteration = 0;

        while (magnitudeSquared <= EscapeRadiusSquared && iteration < options.MaxIterations)
        {
            var newZx = zx * zx - zy * zy + cx;
            var newZy = 2.0 * zx * zy + cy;

            zx = newZx;
            zy = newZy;

            magnitudeSquared = zx * zx + zy * zy;

            iteration++;
        }

        var offset = x * 4;
        
        if (magnitudeSquared <= EscapeRadiusSquared)
        {
            rowBuffer[offset] = 0;
            rowBuffer[offset + 1] = 0;
            rowBuffer[offset + 2] = 0;
            rowBuffer[offset + 3] = 255;

            return;
        }

        var magnitude = Math.Sqrt(magnitudeSquared);

        var smoothIterations = 
            iteration + 1.0
            - Math.Log(Math.Log(magnitude)) / Math.Log(2.0);

        WriteColor(rowBuffer, offset, smoothIterations, options);
    }

    private static void WriteColor(
        byte[] pixels,
        int offset,
        double smoothIterations,
        MandelbrotOptions options)
    {
        var normalized = smoothIterations / options.MaxIterations;

        var angle = normalized * options.ColorCycles * 2.0 * Math.PI;

        var phase = 2.0 * Math.PI / 3.0;

        var red = 127.5 + 127.5 * Math.Cos(angle);
        var green = 127.5 + 127.5 * Math.Cos(angle - phase);
        var blue = 127.5 + 127.5 * Math.Cos(angle + phase);

        pixels[offset] = ToByte(red);
        pixels[offset + 1] = ToByte(green);
        pixels[offset + 2] = ToByte(blue);
        pixels[offset + 3] = 255;
    }

    private static byte ToByte(double value)
        => (byte)Math.Clamp((int)Math.Round(value), 0, 255);

    private static void Validate(MandelbrotOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (options.Width <= 0 || options.Width > 4096)
            throw new ArgumentOutOfRangeException(nameof(options), options.Width, "Width must be positive and less than 4096");
        if (options.Height <= 0 || options.Height > 4096)
            throw new ArgumentOutOfRangeException(nameof(options), options.Height, "Height must be positive and less than 4096");
        if (options.MaxIterations <= 0 || options.MaxIterations > 100_000)
            throw new ArgumentOutOfRangeException(nameof(options), options.MaxIterations, "Max iterations must be positive and less than 100_000");
        if (options.CenterX > options.Width / 2 || options.CenterX < -(options.Width / 2))
            throw new ArgumentOutOfRangeException(nameof(options), options.CenterX, "X-axis out of range");
        if (options.CenterY > options.Height / 2 || options.CenterY < -(options.Height / 2))
            throw new ArgumentOutOfRangeException(nameof(options), options.Height, "Y-axis out of range");
        if (options.Zoom <= 0 || options.Zoom > 1000)
            throw new ArgumentOutOfRangeException(nameof(options), options.Zoom, "Zoom must be positive and less than 1000");
    }
}