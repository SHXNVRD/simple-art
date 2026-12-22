using System.Diagnostics;
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;
using Client.Worker.Requests;
using Core.Abstractions;
using Core.Fonts;
using Core.Generators.Glyph;
using Core.Generators.Lunar;
using Core.Generators.Mandelbrot;
using Core.Shared;
using SkiaSharp;

namespace Client.Worker;

[SupportedOSPlatform("browser")]
public static partial class WorkerMethods
{
    private static readonly ISkiaTypefaceProvider SkiaTypefaceProvider = new EmbeddedSkiaTypefaceProvider();

    [JSExport]
    private static string GenerateMandelbrot(string requestJson)
    {
        var stopWatch = Stopwatch.StartNew();
        
        try
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(requestJson);

            var request = ArtJson.Deserialize<GenerateMandelbrotRequest>(requestJson);
            var options = new MandelbrotOptions
            {
                Width = request.Width,
                Height = request.Height,
                CenterX = request.CenterX,
                CenterY = request.CenterY,
                ColorCycles = request.ColorCycles,
                Colors = request.Colors,
                MaxIterations = request.MaxIterations,
                Zoom = request.Zoom
            };

            var result = Render(options, new MandelbrotGenerator(), options.Width, options.Height);

            return ArtJson.Serialize(result);
        }
        finally
        {
            stopWatch.Stop();
            Console.WriteLine(
                $"WorkerMethods.GenerateMandelbrot: {stopWatch.ElapsedMilliseconds:F2} ms");

        }
    }

    [JSExport]
    private static string GenerateLunar(string requestJson)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(requestJson);
        
        var request = ArtJson.Deserialize<GenerateLunarRequest>(requestJson);
        var options = new LunarOptions
        {
            Width = request.Width,
            Height = request.Height,
            CraterMaxRadius = request.CraterMaxRadius,
            CraterMinRadius = request.CraterMinRadius,
            CratersCount = request.CratersCount,
            LightDegree = request.LightDegree,
            Seed = request.Seed
        };
        
        var result = Render(options, new LunarGenerator(), options.Width, options.Height);
        
        return ArtJson.Serialize(result);
    }

    [JSExport]
    private static string GenerateGlyphArt(string requestJson)
    {
        ArgumentNullException.ThrowIfNull(requestJson);

        var request = ArtJson.Deserialize<GenerateGlyphRequest>(requestJson);
        var options = new GlyphOptions
        {
            Width = request.Width,
            Height = request.Height,
            Background = request.Background,
            Foregrounds = request.Foregrounds,
            FontName = request.FontName,
            FontSize = request.FontSize,
            ForegroundMinOpacity = request.ForegroundMinOpacity,
            Glyphs = request.Glyphs,
            GlyphColorSelection = request.GlyphColorSelection,
            MinSectionLength = request.MinSectionLength,
            MaxSectionLength = request.MaxSectionLength,
            MaxVirtualGlyphsAbove = request.MaxVirtualGlyphsAbove,
            Seed = request.Seed
        };

        var generator = new GlyphGenerator(SkiaTypefaceProvider);
        var result = Render(options, generator, options.Width, options.Height);

        return ArtJson.Serialize(result);
    }
    
    private static ArtGenerationResult Render<TOptions>(
        TOptions options,
        IArtGenerator<TOptions> generator,
        int width,
        int height)
    {
        var imageInfo = new SKImageInfo(
            width,
            height,
            SKColorType.Rgba8888,
            SKAlphaType.Opaque);

        using var surface = SKSurface.Create(imageInfo)
                            ?? throw new InvalidOperationException("Could not create Skia surface.");

        generator.Draw(surface.Canvas, options, new GenerationContext(CancellationToken.None));

        using var image = surface.Snapshot();
        using var pngData = image.Encode(SKEncodedImageFormat.Png, 100)
                            ?? throw new InvalidOperationException("Could not encode the generated image as PNG.");

        return new ArtGenerationResult(Convert.ToBase64String(pngData.ToArray()), width, height);
    }
}
