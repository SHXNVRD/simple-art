using Core.Generators.Glyph;
using SkiaSharp;

namespace Client.Pages.Glyph;

public sealed class GlyphSettings
{
    public GlyphSettings() : this(new GlyphOptions())
    { }

    public GlyphSettings(GlyphOptions options)
    {
        Width = options.Width;
        Height = options.Height;
        FontSize = options.FontSize;
        FontName = options.FontName;
        Foregrounds = [.. options.Foregrounds];
        Background = options.Background;
        Glyphs = new string(options.Glyphs.ToArray());
        MaxVirtualGlyphsAbove = options.MaxVirtualGlyphsAbove;
        ForegroundMinOpacity = options.ForegroundMinOpacity;
        MinSectionLength = options.MinSectionLength;
        MaxSectionLength = options.MaxSectionLength;
        GlyphColorSelection = options.GlyphColorSelection;
        Seed = options.Seed;
    }

    public int Width { get; set; }

    public int Height { get; set; }

    public float FontSize { get; set; }

    public string FontName { get; set; }

    public List<SKColor> Foregrounds { get; set; }

    public SKColor Background { get; set; }

    public string Glyphs { get; set; }

    public int MaxVirtualGlyphsAbove { get; set; }

    public float ForegroundMinOpacity { get; set; }

    public int MinSectionLength { get; set; }

    public int MaxSectionLength { get; set; }

    public GlyphColorSelection GlyphColorSelection { get; set; }

    public int Seed { get; set; }
}