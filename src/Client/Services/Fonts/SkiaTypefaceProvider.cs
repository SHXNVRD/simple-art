using System.Collections.Concurrent;
using Core.Shared;
using SkiaSharp;

namespace Client.Services.Fonts;

public sealed class SkiaTypefaceProvider(HttpClient httpClient) : ISkiaTypefaceProvider, IDisposable
{
    private readonly ConcurrentDictionary<string, SKTypeface> _loadedTypefaces = new(StringComparer.Ordinal);

    private readonly SemaphoreSlim _loadLock = new(1, 1);

    public IReadOnlyList<FontAsset> AvailableFonts => BuiltInFonts.All;

    public async Task EnsureLoadedAsync(string fontId, CancellationToken cancellationToken = default)
    {
        if (_loadedTypefaces.ContainsKey(fontId))
            return;

        var asset = BuiltInFonts.GetRequired(fontId);

        await _loadLock.WaitAsync(cancellationToken);

        try
        {
            if (_loadedTypefaces.ContainsKey(fontId))
                return;

            var bytes = await httpClient.GetByteArrayAsync(asset.Path, cancellationToken);
            
            using var data = SKData.CreateCopy(bytes);
            var typeface = SKTypeface.FromData(data)
                ?? throw new InvalidOperationException($"Failed to load font '{asset.Name}'");

            _loadedTypefaces.TryAdd(fontId, typeface);
        }
        finally
        {
            _loadLock.Release();
        }
    }

    public SKTypeface GetTypeface(string fontId)
        => _loadedTypefaces.TryGetValue(fontId, out var typeface)
            ? typeface 
            : throw new InvalidOperationException($"Font '{fontId}' has not been loaded");

    public void Dispose()
    {
        foreach (var typeface in _loadedTypefaces.Values)
        {
            typeface.Dispose();
        }

        _loadedTypefaces.Clear();

        _loadLock.Dispose();
    }
}