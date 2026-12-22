using Client.Services.Generation;
using Client.Worker;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace Client.Components;

public abstract class GeneratorPageBase<TSettings> : ComponentBase
    where TSettings : class
{
    [Inject]
    protected IArtGenerationService GenerationService { get; set; } = null!;

    [Inject]
    protected IJSRuntime JS { get; set; } = null!;

    protected TSettings Settings { get; set; } = null!;

    protected GeneratedImage? Image { get; private set; }

    protected bool IsGenerating { get; private set; }

    protected string? ErrorMessage { get; private set; }

    protected abstract string GeneratorName { get; }

    protected abstract TSettings CreateDefaultSettings();

    protected abstract TSettings RandomizeSettings();

    protected abstract Task<ArtGenerationResult> GenerateAsync(TSettings settings);

    protected override void OnInitialized()
    {
        Settings = CreateDefaultSettings();
    }

    protected async Task ApplyAsync()
    {
        if (IsGenerating)
            return;

        ErrorMessage = null;
        IsGenerating = true;

        try
        {
            var result = await GenerateAsync(Settings);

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

        Settings = RandomizeSettings();
        await ApplyAsync();
    }

    protected async Task DownloadAsync()
    {
        if (Image is null)
            return;

        try
        {
            var fileName = $"{GeneratorName}-{Image.Width}x{Image.Height}.png";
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
