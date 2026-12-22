using Core.Fonts;
using SkiaSharp;

namespace Core.Generators.Glyph;

public sealed record GlyphOptions
{
    public int Width { get; init; } = 1024;
    public int Height { get; init; } = 1024;

    public float FontSize { get; init; } = 36f;
    public string FontName { get; init; } = EmbeddedFonts.DefaultFontName;

    public IReadOnlyCollection<SKColor> Foregrounds { get; init; } = [SKColors.White];
    public SKColor Background { get; init; } = SKColors.Black;

    public IReadOnlyList<char> Glyphs { get; init; } = ['0', '1'];
    public int MaxVirtualGlyphsAbove { get; init; } = 8;

    public float ForegroundMinOpacity { get; init; } = 0.1f;

    public int MinSectionLength { get; init; } = 2;
    public int MaxSectionLength { get; init; } = 10;

    public GlyphColorSelection GlyphColorSelection { get; init; } = GlyphColorSelection.PerGlyphSection;
    public int Seed { get; init; } = 0;
}
