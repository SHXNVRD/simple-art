using System.Diagnostics;

namespace Core.Abstractions;

public sealed class GenerationContext
{
    private const int YieldIntervalMilliseconds = 50;

    private readonly long _yieldInterval = Math.Max(
        1, 
        Stopwatch.Frequency * YieldIntervalMilliseconds / 1000);

    private long _lastYieldTimestamp;

    public GenerationContext(CancellationToken cancellationToken)
    {
        CancellationToken = cancellationToken;
        _lastYieldTimestamp = Stopwatch.GetTimestamp();
    }

    public CancellationToken CancellationToken { get; }

    public ValueTask CheckpointAsync()
    {
        CancellationToken.ThrowIfCancellationRequested();

        if (Stopwatch.GetTimestamp() - _lastYieldTimestamp < _yieldInterval)
            return ValueTask.CompletedTask;

        return YieldAsync();
    }

    private async ValueTask YieldAsync()
    {
        await Task.Delay(1, CancellationToken);
        _lastYieldTimestamp = Stopwatch.GetTimestamp();
        CancellationToken.ThrowIfCancellationRequested();
    }
}
