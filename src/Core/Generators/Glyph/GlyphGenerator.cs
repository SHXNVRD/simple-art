using System.Text;
using Core.Abstractions;
using Core.Coloring;
using Core.Extensions;
using Core.Fonts;
using Core.Shared;
using SkiaSharp;

namespace Core.Generators.Glyph;

public sealed class GlyphGenerator(ISkiaTypefaceProvider typefaceProvider) : IArtGenerator<GlyphOptions>
{
    public const int MinWidth = 1;
    public const int MaxWidth = 4096;
    public const int MinHeight = 1;
    public const int MaxHeight = 4096;

    public const float MinFontSize = 1f;
    public const float MaxFontSize = 512f;

    public const int MinVirtualGlyphsAbove = 0;
    public const int MaxVirtualGlyphsAbove = 100;

    public const int MinSectionLengthValue = 1;
    public const int MaxSectionLengthValue = 1000;

    public const int MaxGlyphsCount = 128;

    public const int MinSeed = 0;

    private static readonly string Glyphs = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789#@$%&*+=-/";

    public static GlyphOptions RandomizeOptions(Random random)
    {
        ArgumentNullException.ThrowIfNull(random);

        return new GlyphOptions
        {
            Width = 1024,
            Height = 1024,
            FontSize = random.Next(14, 64),
            FontName = EmbeddedFonts.FontsNames[random.Next(EmbeddedFonts.FontsNames.Length)],
            Foregrounds = ColorPalettesCatalog.GetRandomRequired(random),
            Background = SKColors.LightSlateGray,
            Glyphs = GetRandomGlyphs(random),
            MaxVirtualGlyphsAbove = random.Next(3, 8),
            ForegroundMinOpacity = random.NextSingle(0.1f, 0.6f),
            MinSectionLength = 7,
            MaxSectionLength = 16,
            GlyphColorSelection = random.Next(2) == 0
                ? GlyphColorSelection.PerGlyph
                : GlyphColorSelection.PerGlyphSection,
            Seed = random.Next()
        };

        static string GetRandomGlyphs(Random random)
        {
            var iterations = random.Next(1, 16);
            var glyphs = new char[iterations];

            for (var i = 0; i < iterations;)
            {
                var glyph = Glyphs[random.Next(Glyphs.Length)];
                if (glyphs.Contains(glyph))
                    continue;

                glyphs[i] = glyph;

                i++;
            }

            return glyphs.ToString()!;
        }
    }

    public void Draw(SKCanvas canvas, GlyphOptions options, GenerationContext context)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(context);
        Validate(options);

        var random = new Random(options.Seed);

        var typeface = typefaceProvider.GetTypeface(options.FontName);
        using var font = new SKFont(typeface, options.FontSize);

        using var paint = new SKPaint();
        paint.IsAntialias = true;
        paint.Style = SKPaintStyle.Fill;

        // Рассчитываем размеры ячейки сетки
        var metrics = font.Metrics;

        // Измеряем ширину каждого символа
        // Это позволяет использовать не только моноширные шрифты
        var glyphAdvances = options.Glyphs.ToDictionary(
            symbol => symbol,
            symbol => font.MeasureText(symbol.ToString()));

        var cellWidth = MathF.Ceiling(glyphAdvances.Values.Max());
        var cellHeight = MathF.Ceiling(metrics.Bottom - metrics.Top + metrics.Leading);

        if (cellWidth <= 0 || cellHeight <= 0)
            throw new InvalidOperationException("Invalid font metrics.");

        var columns = (int)MathF.Floor(options.Width / cellWidth);
        var rows = (int)MathF.Floor(options.Height / cellHeight);

        canvas.Clear(options.Background);

        for (var column = 0; column < columns; column++)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            GenerateColumn(
                canvas,
                font,
                paint,
                metrics,
                glyphAdvances,
                options,
                [..options.Foregrounds],
                [..options.Glyphs],
                random,
                context,
                column,
                rows,
                cellWidth,
                cellHeight);
        }
    }

    private static void GenerateColumn(
        SKCanvas canvas,
        SKFont font,
        SKPaint paint,
        SKFontMetrics metrics,
        IReadOnlyDictionary<char, float> glyphAdvances,
        GlyphOptions options,
        SKColor[] foregrounds,
        char[] glyphs,
        Random random,
        GenerationContext context,
        int column,
        int totalRows,
        float cellWidth,
        float cellHeight)
    {
        var currentRow = 0;

        // Пока в столбце остаются свободные строки,
        // создаём очередной подстолбец
        while (currentRow < totalRows)
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            var remainingRows = totalRows - currentRow;

            var sectionLength = GetSectionLength(random, remainingRows, 
                options.MinSectionLength, options.MaxSectionLength);
            
            var virtualGlyphsAbove = currentRow == 0
                ? random.Next(0, options.MaxVirtualGlyphsAbove + 1)
                : 0;
            
            var sectionColor = options.GlyphColorSelection == GlyphColorSelection.PerGlyphSection
                ? GetRandomColor(foregrounds, random)
                : SKColors.Transparent;

            // Заполняем текущую секцию столбца
            for (var i = 0; i < sectionLength; i++)
            {
                context.CancellationToken.ThrowIfCancellationRequested();

                var baseColor = options.GlyphColorSelection switch
                {
                    GlyphColorSelection.PerGlyph => GetRandomColor(foregrounds, random),
                    GlyphColorSelection.PerGlyphSection => sectionColor,
                    _ => throw new ArgumentOutOfRangeException(nameof(options.GlyphColorSelection))
                };

                var alpha = CalculateAlpha(i, sectionLength, virtualGlyphsAbove, options.ForegroundMinOpacity);
                var color = baseColor.WithAlpha(alpha);
                var symbol = glyphs[random.Next(glyphs.Length)];
                var glyph = new Glyph(symbol, color);

                DrawGlyph(canvas, glyph, font, paint, metrics,
                    glyphAdvances[symbol], column, currentRow, cellWidth, cellHeight);

                currentRow++;
            }
        }
    }

    private static int GetSectionLength(Random random, int remainingRows, int minLength, int maxLength)
    {
        var upperBound = Math.Min(maxLength, remainingRows);
        
        return upperBound < minLength 
            ? remainingRows 
            : random.Next(minLength, upperBound + 1);
    }

    private static byte CalculateAlpha(int glyphIndex, int sectionLength, int virtualGlyphsAbove, float minOpacity)
    {
        var totalLength = sectionLength + virtualGlyphsAbove;
        var currentIndex = glyphIndex + virtualGlyphsAbove;
        
        var progress = totalLength == 1
            ? 0f
            : currentIndex / (float)(totalLength - 1);

        // Линейное уменьшение непрозрачности.
        var opacity = 1f - progress * (1f - minOpacity);

        return (byte)Math.Clamp(
            (int)MathF.Round(opacity * byte.MaxValue),
            0,
            byte.MaxValue);
    }

    private static SKColor GetRandomColor(SKColor[] colors, Random random)
        => colors[random.Next(colors.Length)];

    private static void DrawGlyph(
        SKCanvas canvas,
        Glyph glyph,
        SKFont font,
        SKPaint paint,
        SKFontMetrics metrics,
        float glyphAdvance,
        int column,
        int row,
        float cellWidth,
        float cellHeight)
    {
        var text = glyph.Symbol.ToString();

        // Центрируем символ внутри ячейки по горизонтали
        var x = column * cellWidth + (cellWidth - glyphAdvance) / 2f;
        
        var baselineY = row * cellHeight - metrics.Top;

        paint.Color = glyph.Color;

        canvas.DrawText(text, x, baselineY, SKTextAlign.Left, font, paint);
    }

    private static void Validate(GlyphOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);
        
        if (options.Width < MinWidth || options.Width > MaxWidth)
            throw new ArgumentOutOfRangeException(nameof(options.Width), options.Width,
                $"Width must be between {MinWidth} and {MaxWidth}.");

        if (options.Height < MinHeight || options.Height > MaxHeight)
            throw new ArgumentOutOfRangeException(nameof(options.Height), options.Height,
                $"Height must be between {MinHeight} and {MaxHeight}.");

        if (options.FontSize < MinFontSize || options.FontSize > MaxFontSize || !float.IsFinite(options.FontSize))
        {
            throw new ArgumentOutOfRangeException(nameof(options.FontSize), options.FontSize,
                $"Font size must be between {MinFontSize} and {MaxFontSize}.");
        }

        if (string.IsNullOrWhiteSpace(options.FontName))
            throw new ArgumentException("Font family is required.");

        if (string.IsNullOrWhiteSpace(options.Glyphs))
            throw new ArgumentException("At least one non-whitespace glyph is required.");
        
        if (options.Glyphs.Length > MaxGlyphsCount)
            throw new ArgumentOutOfRangeException(nameof(options.Glyphs.Length), options.Glyphs.Length,
                $"Count of glyphs must be between 1 and {MaxGlyphsCount}.");

        if (options.Foregrounds is null || options.Foregrounds.Count == 0)
            throw new ArgumentException("At least one foreground color is required.");

        if (options.ForegroundMinOpacity is < 0 or > 1 ||
            !float.IsFinite(options.ForegroundMinOpacity))
        {
            throw new ArgumentOutOfRangeException(nameof(options.ForegroundMinOpacity), options.ForegroundMinOpacity,
                $"Foreground opacity must be between 0 and 1");
        }

        if (options.MinSectionLength < MinSectionLengthValue ||
            options.MinSectionLength > MaxSectionLengthValue)
        {
            throw new ArgumentOutOfRangeException(
                nameof(options.MinSectionLength), options.MinSectionLength,
                $"Min section length must be between {MinSectionLengthValue} and {MaxSectionLengthValue}.");
        }

        if (options.MaxSectionLength < options.MinSectionLength ||
            options.MaxSectionLength > MaxSectionLengthValue)
        {
            throw new ArgumentOutOfRangeException(
                nameof(options.MaxSectionLength), options.MaxSectionLength,
                $"Max section length must be between MinSectionLength and {MaxSectionLengthValue}.");
        }

        if (options.MaxVirtualGlyphsAbove < MinVirtualGlyphsAbove ||
            options.MaxVirtualGlyphsAbove > MaxVirtualGlyphsAbove)
        {
            throw new ArgumentOutOfRangeException(
                nameof(options.MaxVirtualGlyphsAbove), options.MaxVirtualGlyphsAbove,
                $"Max virtual glyphs above must be between {MinVirtualGlyphsAbove} and {MaxVirtualGlyphsAbove}.");
        }

        if (options.Seed < MinSeed)
            throw new ArgumentOutOfRangeException(nameof(options.Seed), options.Seed,
                "Seed must be non-negative.");

        if (!Enum.IsDefined(options.GlyphColorSelection))
            throw new ArgumentOutOfRangeException(nameof(options.GlyphColorSelection));
    }
}