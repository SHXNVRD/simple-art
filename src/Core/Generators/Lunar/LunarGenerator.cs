using Core.Abstractions;
using Core.Extensions;
using SkiaSharp;

namespace Core.Generators.Lunar;

public sealed class LunarGenerator : IArtGenerator<LunarOptions>
{
    public const int MinWidth = 1;
    public const int MaxWidth = 4096;
    public const int MinHeight = 1;
    public const int MaxHeight = 4096;

    public const int MinCratersCount = 0;
    public const int MaxCratersCount = 1000;

    public const float MinCraterRadius = 0.1f;
    public const float MaxCraterRadius = 2048f;

    public const float MinLightDegree = 0f;
    public const float MaxLightDegree = 360f;

    public const float MinOpacity = 0f;
    public const float MaxOpacity = 1f;

    public const int MinSeed = 0;

    private const float CraterCavityRadiusFactor = 0.85f;
    
    private const float BackgroundDarkCraterRadiusFactor = 3f;
    private const float BackgroundLightCraterRadiusFactor = 0.3f;
    
    private const float CraterShadowOpacity = 0.7f;
    private const float CraterLightOpacity = 0.7f;


    public static LunarOptions RandomizeOptions(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);
        
        return new LunarOptions
        {
            Width = 512,
            Height = 512,
            CratersCount = random.Next(MinCratersCount, 64),
            CraterMinRadius = 12f,
            CraterMaxRadius = 64f,
            LightDegree = (float)random.NextDouble(MinLightDegree, MaxLightDegree),
            Seed = random.Next()
        };
    }

    private static readonly SKColor BackgroundColor = new(250, 230, 173);
    private static readonly SKColor BackgroundLightColor = new(255, 242, 215);
    private static readonly SKColor BackgroundDarkColor = new(220, 193, 142);
    private static readonly SKColor CraterCavityColor = new(232, 196, 136);
    private static readonly SKColor CraterShadowColor = new(238, 203, 144);
    private static readonly SKColor CraterLightColor = new(254, 251, 224);

    public async Task DrawAsync(SKCanvas canvas, LunarOptions options, GenerationContext context)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(context);
        Validate(options);
        
        var random = new Random(options.Seed);

        await DrawBackgroundAsync(canvas, options, random, context);

        if (options.CratersCount == 0)
            return;

        var craters = await CreateCratersAsync(options, random, context);

        var lightDirection = options.LightDegree.ToSkPoint();

        // Рисуем тени основных кратеров
        await DrawCratersShadowAsync(canvas, options, craters, lightDirection, context);

        // Рисуем освещённые участки основных кратеров
        await DrawCratersLightAsync(canvas, options, craters, lightDirection, context);

        // Рисуем кольца и углубления кратеров
        await DrawCratersCavityAndRingAsync(canvas, options, craters, context);
    }

    private static async Task DrawBackgroundAsync(
        SKCanvas canvas,
        LunarOptions options,
        Random random,
        GenerationContext context)
    {
        canvas.Clear(BackgroundColor);

        using var darkPaint = CreateFillPaint(BackgroundDarkColor);
        using var lightPaint = CreateFillPaint(BackgroundLightColor);

        var darkMaxRadius = options.CraterMaxRadius * BackgroundDarkCraterRadiusFactor;
        var darkMinRadius = options.CraterMinRadius * BackgroundDarkCraterRadiusFactor;

        for (var i = 0; i < options.CratersCount; i++)
        {
            await context.CheckpointAsync();

            var x = random.Next(options.Width + 1);
            var y = random.Next(options.Height + 1);

            var radius = random.NextSingle(darkMinRadius, darkMaxRadius);

            canvas.DrawCircle(
                x,
                y,
                radius,
                darkPaint);
        }

        var lightMinRadius = options.CraterMinRadius * BackgroundLightCraterRadiusFactor;
        var lightMaxRadius = options.CraterMaxRadius * BackgroundLightCraterRadiusFactor;

        for (var i = 0; i < options.CratersCount; i++)
        {
            await context.CheckpointAsync();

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

    private static async Task<Crater[]> CreateCratersAsync(
        LunarOptions options, 
        Random random, 
        GenerationContext context)
    {
        var craters = new Crater[options.CratersCount];

        for (var i = 0; i < craters.Length; i++)
        {
            await context.CheckpointAsync();

            var x = random.NextSingle() * options.Width;
            var y = random.NextSingle() * options.Height;

            var radius = random.NextSingle(options.CraterMinRadius, options.CraterMaxRadius);

            craters[i] = new Crater(x, y, radius);
        }

        return craters;
    }

    private static async Task DrawCratersShadowAsync(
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
            await context.CheckpointAsync();

            //var offset = MathF.Sqrt(crater.Radius);
            
            var shadowX = crater.X + lightDirection.X * crater.Radius * 0.25f;
            var shadowY = crater.Y + lightDirection.Y * crater.Radius * 0.25f;

            layerCanvas.DrawCircle(shadowX, shadowY, crater.Radius, paint);
        }

        await context.CheckpointAsync();
        CompositeLayer(canvas, surface, SKBlendMode.Multiply, CraterShadowOpacity);
    }

    private static async Task DrawCratersLightAsync(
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
            await context.CheckpointAsync();

            var offset = crater.Radius / 10f;

            var lightX = crater.X - lightDirection.X * offset;
            var lightY = crater.Y - lightDirection.Y * offset;

            layerCanvas.DrawCircle(lightX, lightY, crater.Radius, paint);
        }

        await context.CheckpointAsync();
        CompositeLayer(canvas, surface, SKBlendMode.Screen, CraterLightOpacity);
    }

    private static async Task DrawCratersCavityAndRingAsync(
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
            await context.CheckpointAsync();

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
        await context.CheckpointAsync();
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
        ArgumentNullException.ThrowIfNull(options);

        if (options.Width < MinWidth || options.Width > MaxWidth)
            throw new ArgumentOutOfRangeException(nameof(options.Width), options.Width,
                $"Width must be between {MinWidth} and {MaxWidth}.");
        if (options.Height < MinHeight || options.Height > MaxHeight)
            throw new ArgumentOutOfRangeException(nameof(options.Height), options.Height,
                $"Height must be between {MinHeight} and {MaxHeight}.");
        if (options.CratersCount < MinCratersCount || options.CratersCount > MaxCratersCount)
            throw new ArgumentOutOfRangeException(nameof(options.CratersCount), options.CratersCount,
                $"Craters count must be between {MinCratersCount} and {MaxCratersCount}.");
        if (!float.IsFinite(options.CraterMinRadius) ||
            options.CraterMinRadius < MinCraterRadius ||
            options.CraterMinRadius > MaxCraterRadius)
        {
            throw new ArgumentOutOfRangeException(nameof(options.CraterMinRadius), options.CraterMinRadius,
                $"Crater min radius must be between {MinCraterRadius} and {MaxCraterRadius}.");
        }
        if (!float.IsFinite(options.CraterMaxRadius) ||
            options.CraterMaxRadius < options.CraterMinRadius ||
            options.CraterMaxRadius > MaxCraterRadius)
        {
            throw new ArgumentOutOfRangeException(nameof(options.CraterMaxRadius), options.CraterMaxRadius,
                $"Crater max radius must be between CraterMinRadius and {MaxCraterRadius}.");
        }
        if (!float.IsFinite(CraterShadowOpacity) ||
            CraterShadowOpacity < MinOpacity ||
            CraterShadowOpacity > MaxOpacity)
        {
            throw new ArgumentOutOfRangeException(nameof(CraterShadowOpacity), CraterShadowOpacity,
                $"Crater shadow opacity must be between {MinOpacity} and {MaxOpacity}.");
        }
        if (!float.IsFinite(CraterLightOpacity) ||
            CraterLightOpacity < MinOpacity ||
            CraterLightOpacity > MaxOpacity)
        {
            throw new ArgumentOutOfRangeException(nameof(CraterLightOpacity), CraterLightOpacity,
                $"Crater light opacity must be between {MinOpacity} and {MaxOpacity}.");
        }
        if (!float.IsFinite(options.LightDegree) ||
            options.LightDegree < MinLightDegree ||
            options.LightDegree > MaxLightDegree)
        {
            throw new ArgumentOutOfRangeException(nameof(options.LightDegree), options.LightDegree,
                $"Light degree must be between {MinLightDegree} and {MaxLightDegree}.");
        }
        if (options.Seed < MinSeed)
            throw new ArgumentOutOfRangeException(nameof(options.Seed), options.Seed, "Seed must be non-negative.");
    }
}