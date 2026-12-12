using SkiaSharp;

namespace Core.Extensions;

public static class MathExtensions
{
    public static SKPoint ToSkPoint(this float degree)
    {
        var degreeRadians = float.DegreesToRadians(degree);
        
        return new SKPoint(
            MathF.Cos(degreeRadians),
            MathF.Sin(degreeRadians));
    }
}