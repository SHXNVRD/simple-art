using System.Reflection;
using Core.Shared;
using SkiaSharp;

namespace Core.Fonts;

public class EmbeddedSkiaTypefaceProvider : ISkiaTypefaceProvider, IDisposable
{
    private readonly Dictionary<string, SKTypeface> _cache = new(StringComparer.OrdinalIgnoreCase);
    
    public SKTypeface GetTypeface(string fontName)
    {
        if (string.IsNullOrWhiteSpace(fontName))
            throw new ArgumentNullException(nameof(fontName));
        
        if (_cache.TryGetValue(fontName, out var cached))
            return cached;

        var path = EmbeddedFonts.GetRequired(fontName);
        var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(path);
        var typeface = SKTypeface.FromStream(stream);
        
        if (typeface.IsEmpty)
        {
            typeface.Dispose();
            throw new InvalidOperationException($"Font '{fontName}' loaded in the worker is empty.");
        }
        
        _cache[fontName] = typeface;
        return typeface;
    }

    public void Dispose()
    {
        foreach (var typeface in _cache.Values)
            typeface.Dispose();
        
        _cache.Clear();
    }
}