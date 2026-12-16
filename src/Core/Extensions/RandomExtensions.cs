namespace Core.Extensions;

public static class RandomExtensions
{
    public static float NextSingle(this Random random, float minimum, float maximum)
        => minimum + random.NextSingle() * (maximum - minimum);

    public static double NextDouble(this Random random, double minimum, double maximum)
        => minimum + random.NextDouble() * (maximum - minimum);
}