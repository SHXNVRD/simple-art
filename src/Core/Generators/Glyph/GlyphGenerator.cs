using Core.Abstractions;
using Core.Shared;
using SkiaSharp;

namespace Core.Generators.Glyph;

public sealed class GlyphGenerator(ISkiaTypefaceProvider typefaceProvider) : IArtGenerator<GlyphOptions>
{
    public void Draw(SKCanvas canvas, GlyphOptions options, GenerationContext context)
    {
        ArgumentNullException.ThrowIfNull(canvas);
        ArgumentNullException.ThrowIfNull(context);
        Validate(options);

        var random = new Random(options.Seed);

        var typeface = typefaceProvider.GetTypeface(options.FontId);
        if (typeface.IsEmpty)
            throw new InvalidOperationException($"Font '{typeface.FamilyName}' is empty.");

        using var font = new SKFont(typeface, options.FontSize);

        using var paint = new SKPaint();
        paint.IsAntialias = true;
        paint.Style = SKPaintStyle.Fill;

        // Рассчитываем размеры ячейки сетки
        var metrics = font.Metrics;

        // Измеряем ширину каждого символа
        // Это позволяет использовать и пропорциональные шрифты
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
                options.Foregrounds,
                options.Glyphs,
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
        
        if (options.Width <= 0)
            throw new ArgumentOutOfRangeException(nameof(options.Width));

        if (options.Height <= 0)
            throw new ArgumentOutOfRangeException(nameof(options.Height));

        if (options.FontSize <= 0 || !float.IsFinite(options.FontSize))
        {
            throw new ArgumentOutOfRangeException(nameof(options.FontSize));
        }

        if (string.IsNullOrWhiteSpace(options.FontId))
            throw new ArgumentException("Font family is required.");

        if (options.Glyphs is null || options.Glyphs.Length == 0)
            throw new ArgumentException("At least one glyph is required.");

        if (options.Foregrounds is null || options.Foregrounds.Length == 0)
            throw new ArgumentException("At least one foreground color is required.");

        if (options.ForegroundMinOpacity is < 0 or > 1 ||
            !float.IsFinite(options.ForegroundMinOpacity))
        {
            throw new ArgumentOutOfRangeException(
                nameof(options.ForegroundMinOpacity));
        }

        if (options.MinSectionLength <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(options.MinSectionLength));
        }

        if (options.MaxSectionLength < options.MinSectionLength)
        {
            throw new ArgumentOutOfRangeException(
                nameof(options.MaxSectionLength));
        }

        if (options.Seed < 0)
            throw new ArgumentOutOfRangeException(nameof(options.Seed));

        if (!Enum.IsDefined(options.GlyphColorSelection))
        {
            throw new ArgumentOutOfRangeException(
                nameof(options.GlyphColorSelection));
        }
    }
}