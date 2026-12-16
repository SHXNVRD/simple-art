namespace Core.Abstractions;

public interface IRandomizableGenerator<out TOptions>
{
    TOptions RandomizeOptions(Random random);
}