using System.Numerics;
using Core.Abstractions;
using Core.Extensions;
using SkiaSharp;

namespace Core.Generators.Lunar;

public sealed class LunarGenerator : IArtGenerator<LunarOptions>
{
    private const float CraterCavityRadiusFactor = 0.85f;

    private static readonly SKColor BackgroundColor = new(250, 230, 173);
    private static readonly SKColor BackgroundLightColor = new(255, 242, 215);
    private static readonly SKColor BackgroundDarkColor = new(220, 193, 142);
    private static readonly SKColor CraterCavityColor = new(232, 196, 136);
    private static readonly SKColor CraterShadowColor = new(238, 203, 144);
    private static readonly SKColor CraterLightColor = new(254, 251, 224);

    public void Draw(SKCanvas canvas, LunarOptions options, GenerationContext context)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(context);
        Validate(options);
        
        var random = new Random(options.Seed);

        DrawBackground(canvas, options, random, context);

        if (options.CratersCount == 0)
            return;

        var craters = CreateCraters(options, random, context);

        var lightDirection = options.LightDegree.ToSkPoint();

        // Рисуем тени основных кратеров
        DrawCratersShadow(canvas, options, craters, lightDirection, context);

        // Рисуем освещённые участки основных кратеров
        DrawCratersLight(canvas, options, craters, lightDirection, context);

        // Рисуем кольца и углубления кратеров
        DrawCratersCavityAndRing(canvas, options, craters, context);
    }

    private static void DrawBackground(
        SKCanvas canvas,
        LunarOptions options,
        Random random,
        GenerationContext context)
    {
        canvas.Clear(BackgroundColor);

        using var darkPaint = CreateFillPaint(BackgroundDarkColor);
        using var lightPaint = CreateFillPaint(BackgroundLightColor);

        var darkMaxRadius = options.CraterMaxRadius * options.BackgroundDarkCraterRadiusFactor;
        var darkMinRadius = options.CraterMinRadius * options.BackgroundDarkCraterRadiusFactor;

        for (var i = 0; i < options.CratersCount; i++)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            var x = random.Next(options.Width + 1);
            var y = random.Next(options.Height + 1);

            var radius = random.NextSingle(darkMinRadius, darkMaxRadius);

            canvas.DrawCircle(
                x,
                y,
                radius,
                darkPaint);
        }

        var lightMinRadius = options.CraterMinRadius * options.BackgroundLightCraterRadiusFactor;
        var lightMaxRadius = options.CraterMaxRadius * options.BackgroundLightCraterRadiusFactor;

        for (var i = 0; i < options.CratersCount; i++)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            var x = random.Next(options.Width + 1);
            var y = random.Next(options.Height + 1);

            var radius = random.NextSingle(lightMinRadius, lightMaxRadius);

            canvas.DrawCircle(
                x,
                y,
                radius,
                lightPaint);

        }
    }

    private static Crater[] CreateCraters(
        LunarOptions options, 
        Random random, 
        GenerationContext context)
    {
        var craters = new Crater[options.CratersCount];

        for (var i = 0; i < craters.Length; i++)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            var x = random.NextSingle() * options.Width;
            var y = random.NextSingle() * options.Height;

            var radius = random.NextSingle(options.CraterMinRadius, options.CraterMaxRadius);

            craters[i] = new Crater(x, y, radius);
        }

        return craters;
    }

    private static void DrawCratersShadow(
        SKCanvas canvas,
        LunarOptions options,
        Crater[] craters,
        SKPoint lightDirection,
        GenerationContext context)
    {
        using var surface = CreateLayer(options.Width, options.Height);

        var layerCanvas = surface.Canvas;

        using var paint = CreateFillPaint(CraterShadowColor);

        foreach (var crater in craters)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            //var offset = MathF.Sqrt(crater.Radius);
            
            var shadowX = crater.X + lightDirection.X * crater.Radius * 0.25f;
            var shadowY = crater.Y + lightDirection.Y * crater.Radius * 0.25f;

            layerCanvas.DrawCircle(shadowX, shadowY, crater.Radius, paint);
        }

        CompositeLayer(canvas, surface, SKBlendMode.Multiply, options.CraterShadowOpacity);
    }

    private static void DrawCratersLight(
        SKCanvas canvas,
        LunarOptions options,
        Crater[] craters,
        SKPoint lightDirection,
        GenerationContext context)
    {
        using var surface = CreateLayer(options.Width, options.Height);

        var layerCanvas = surface.Canvas;

        using var paint = CreateFillPaint(CraterLightColor);

        foreach (var crater in craters)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            var offset = MathF.Sqrt(crater.Radius);

            var lightX = crater.X - lightDirection.X * offset;
            var lightY = crater.Y - lightDirection.Y * offset;

            layerCanvas.DrawCircle(lightX, lightY, crater.Radius, paint);
        }

        CompositeLayer(canvas, surface, SKBlendMode.Screen, options.CraterLightOpacity);
    }

    private static void DrawCratersCavityAndRing(
        SKCanvas canvas,
        LunarOptions options,
        Crater[] craters,
        GenerationContext context)
    {
        using var surface = CreateLayer(options.Width, options.Height);

        var layerCanvas = surface.Canvas;

        using var ringPaint = CreateFillPaint(BackgroundColor);
        using var cavityPaint = CreateFillPaint(CraterCavityColor);

        foreach (var crater in craters)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            // Внешнее кольцо кратера
            layerCanvas.DrawCircle(crater.X, crater.Y, crater.Radius, ringPaint);

            // Внутреннее углубление
            layerCanvas.DrawCircle(
                crater.X,
                crater.Y,
                crater.Radius * CraterCavityRadiusFactor,
                cavityPaint);
        }

        // Кратеры накладываются поверх теней и освещения
        CompositeLayer(canvas, surface, SKBlendMode.SrcOver, 1f);
    }

    private static SKSurface CreateLayer(int width, int height)
    {
        var imageInfo = new SKImageInfo(
            width,
            height,
            SKColorType.Rgba8888,
            SKAlphaType.Premul);

        var surface = SKSurface.Create(imageInfo)
            ?? throw new InvalidOperationException("Failed to create SKSurface.");

        surface.Canvas.Clear(SKColors.Transparent);

        return surface;
    }

    private static void CompositeLayer(
        SKCanvas destination,
        SKSurface source,
        SKBlendMode blendMode,
        float opacity)
    {
        using var image = source.Snapshot();

        var alpha = (byte)Math.Clamp((int)MathF.Round(opacity * 255f), 0, 255);

        using var paint = new SKPaint
        {
            BlendMode = blendMode,
            Color = new SKColor(255, 255, 255, alpha)
        };

        destination.DrawImage(image, new SKPoint(), new SKSamplingOptions(), paint);
    }

    private static SKPaint CreateFillPaint(SKColor color)
    {
        return new SKPaint
        {
            Color = color,
            Style = SKPaintStyle.Fill,
            IsAntialias = true
        };
    }

    private static void Validate(LunarOptions options)
    {
        if (options.Width <= 0 || options.Width > 4096)
            throw new ArgumentOutOfRangeException(nameof(options.Width));
        if (options.Height <= 0 || options.Height > 4096)
            throw new ArgumentOutOfRangeException(nameof(options.Height));
        if (options.CratersCount < 0 || options.CratersCount > 1000)
            throw new ArgumentOutOfRangeException(nameof(options.CratersCount));
        if (!double.IsFinite(options.CraterMaxRadius) || options.CraterMaxRadius < options.CraterMinRadius)
            throw new ArgumentOutOfRangeException(nameof(options.CraterMaxRadius));
        if (options.CraterMinRadius <= 0 || options.CraterMinRadius > options.CraterMaxRadius)
            throw new ArgumentOutOfRangeException(nameof(options.CraterMinRadius));
        if (options.LightDegree < 0.0)
            throw new ArgumentOutOfRangeException(nameof(options.LightDegree));
    }
}