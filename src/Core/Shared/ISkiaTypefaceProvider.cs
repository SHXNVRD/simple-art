using SkiaSharp;

namespace Core.Shared;

public interface ISkiaTypefaceProvider
{
    SKTypeface GetTypeface(string fontName);
}
