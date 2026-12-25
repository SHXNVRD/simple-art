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
    public const string CancelledResult = "__simple_art_cancelled__";
    public const string ErrorResultPrefix = "__simple_art_error__:";

    private static readonly ISkiaTypefaceProvider SkiaTypefaceProvider = new EmbeddedSkiaTypefaceProvider();
    private static readonly Dictionary<int, CancellationTokenSource> CancellationSources = new();

    [JSExport]
    private static async Task<string> GenerateMandelbrot(string requestJson, int requestId)
    {
        using var cancellation = RegisterCancellation(requestId);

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

            var result = await RenderAsync(
                options,
                new MandelbrotGenerator(),
                options.Width,
                options.Height,
                cancellation.Token);

            return ArtJson.Serialize(result);
        }
        catch (OperationCanceledException)
        {
            return CancelledResult;
        }
        catch (Exception ex)
        {
            return ErrorResultPrefix + ex.Message;
        }
        finally
        {
            UnregisterCancellation(requestId);
        }
    }

    [JSExport]
    private static async Task<string> GenerateLunar(string requestJson, int requestId)
    {
        using var cancellation = RegisterCancellation(requestId);
        
        try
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

            var result = await RenderAsync(
                options,
                new LunarGenerator(),
                options.Width,
                options.Height,
                cancellation.Token);

            return ArtJson.Serialize(result);
        }
        catch (OperationCanceledException)
        {
            return CancelledResult;
        }
        catch (Exception ex)
        {
            return ErrorResultPrefix + ex.Message;
        }
        finally
        {
            UnregisterCancellation(requestId);
        }
    }

    [JSExport]
    private static async Task<string> GenerateGlyphArt(string requestJson, int requestId)
    {
        using var cancellation = RegisterCancellation(requestId);

        try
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
            var result = await RenderAsync(
                options,
                generator,
                options.Width,
                options.Height,
                cancellation.Token);

            return ArtJson.Serialize(result);
        }
        catch (OperationCanceledException)
        {
            return CancelledResult;
        }
        catch (Exception ex)
        {
            return ErrorResultPrefix + ex.Message;
        }
        finally
        {
            UnregisterCancellation(requestId);
        }
    }

    [JSExport]
    private static void CancelGeneration(int requestId)
    {
        if (!CancellationSources.TryGetValue(requestId, out var cancellation))
            return;

        try
        {
            cancellation.Cancel();
        }
        catch (ObjectDisposedException)
        {
            // request finished token already disposed
        }
    }

    private static CancellationTokenSource RegisterCancellation(int requestId)
    {
        var cancellation = new CancellationTokenSource();
        CancellationSources[requestId] = cancellation;
        return cancellation;
    }

    private static void UnregisterCancellation(int requestId)
        => CancellationSources.Remove(requestId);

    private static async Task<ArtGenerationResult> RenderAsync<TOptions>(
        TOptions options,
        IArtGenerator<TOptions> generator,
        int width,
        int height,
        CancellationToken cancellationToken)
    {
        var imageInfo = new SKImageInfo(
            width,
            height,
            SKColorType.Rgba8888,
            SKAlphaType.Opaque);

        using var surface = SKSurface.Create(imageInfo)
                            ?? throw new InvalidOperationException("Could not create Skia surface.");

        await generator.DrawAsync(surface.Canvas, options, new GenerationContext(cancellationToken));

        cancellationToken.ThrowIfCancellationRequested();

        using var image = surface.Snapshot();
        using var pngData = image.Encode(SKEncodedImageFormat.Png, 100)
                            ?? throw new InvalidOperationException("Could not encode the generated image as PNG.");

        return new ArtGenerationResult(Convert.ToBase64String(pngData.ToArray()), width, height);
    }
}
