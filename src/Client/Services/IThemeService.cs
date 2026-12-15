namespace Client.Services;

public interface IThemeService
{
    public bool IsDarkMode { get; set; }
    event EventHandler? ThemeChanged;
    void Initialize(bool useDarkModeAsDefault = true);
}