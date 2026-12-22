using Client.Services.Generation;
using Client.Worker;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Client.Components;

public abstract class GeneratorPageBase<TOptions> : ComponentBase
    where TOptions : notnull
{
    [Inject]
    protected IArtGenerationService GenerationService { get; set; } = default!;

    [Inject]
    protected IJSRuntime JS { get; set; } = default!;

    protected TOptions Options { get; set; } = default!;

    protected GeneratedImage? Image { get; private set; }

    protected bool IsGenerating { get; private set; }

    protected string? ErrorMessage { get; private set; }

    protected abstract string GeneratorId { get; }

    protected abstract TOptions CreateDefaultOptions();

    protected abstract TOptions RandomizeOptions();

    protected virtual string? GetRequiredFontId(TOptions options) => null;

    protected override void OnInitialized()
    {
        Options = CreateDefaultOptions();
    }

    protected void SetOptions(Func<TOptions, TOptions> update)
    {
        Options = update(Options);
    }

    protected async Task ApplyAsync()
    {
        if (IsGenerating)
            return;

        ErrorMessage = null;
        IsGenerating = true;

        try
        {
            var optionsSnapshot = Options;
            var request = new ArtGenerationRequest(
                GeneratorId,
                ArtJson.Serialize(optionsSnapshot),
                GetRequiredFontId(optionsSnapshot));

            var result = await GenerationService.GenerateAsync(request);

            Image = new GeneratedImage(
                result.ImageBase64,
                $"data:image/png;base64,{result.ImageBase64}",
                result.Width,
                result.Height);
        }
        catch (OperationCanceledException)
        {
            // Navigation or cancellation: keep the previous preview.
        }
        catch (Exception ex)
        {
            ErrorMessage = ex.Message;
        }
        finally
        {
            IsGenerating = false;
        }
    }

    protected async Task RandomizeAsync()
    {
        if (IsGenerating)
            return;

        Options = RandomizeOptions();
        await ApplyAsync();
    }

    protected async Task DownloadAsync()
    {
        if (Image is null)
            return;

        try
        {
            var fileName = $"{GeneratorId}-{Image.Width}x{Image.Height}.png";
            await JS.InvokeVoidAsync("simpleArt.downloadBase64", fileName, Image.Base64, "image/png");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Не удалось скачать изображение: {ex.Message}";
        }
    }
}

public sealed record GeneratedImage(
    string Base64,
    string DataUrl,
    int Width,
    int Height);
