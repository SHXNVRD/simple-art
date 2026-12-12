namespace Core.Extensions;

public static class RandomExtensions
{
    public static float NextSingle(this Random random, float minimum, float maximum)
        => minimum + random.NextSingle() * (maximum - minimum);
}