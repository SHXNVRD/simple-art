using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using System.Text.Json;
using Core.Abstractions;
using Core.Generators.Mandelbrot;
using SkiaSharp;

namespace Client.Worker;

// Define [JSExport] methods here to run them in a Web Worker.
// Call them from your Blazor app using WebWorkerClient.InvokeAsync.
// Example: await worker.InvokeAsync<string>("Client.Worker.WorkerMethods.Greet", ["World"]);

[SupportedOSPlatform("browser")]
public static partial class WorkerMethods
{
    [JSExport]
    public static string GenerateMandelbrot(string optionsJson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(optionsJson);

        var options = JsonSerializer.Deserialize<MandelbrotOptions>(optionsJson)
                      ?? throw new InvalidOperationException("Could not deserialize Mandelbrot options.");

        var imageInfo = new SKImageInfo(
            options.Width,
            options.Height,
            SKColorType.Rgba8888,
            SKAlphaType.Opaque);

        using var surface = SKSurface.Create(imageInfo)
                            ?? throw new InvalidOperationException("Could not create Skia surface.");

        var generator = new MandelbrotGenerator();
        generator.Draw(surface.Canvas, options, new GenerationContext(CancellationToken.None));

        using var image = surface.Snapshot();
        using var pngData = image.Encode(SKEncodedImageFormat.Png, 100)
                            ?? throw new InvalidOperationException("Could not encode the generated image as PNG.");

        return Convert.ToBase64String(pngData.ToArray());
    }
}
