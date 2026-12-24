using MudBlazor;

namespace Client.Services;

public interface IThemeService
{
    public MudTheme Default { get; }
    public bool IsDarkMode { get; set; }
    event EventHandler? ThemeChanged;
    void Initialize(bool useDarkModeAsDefault = true);
}