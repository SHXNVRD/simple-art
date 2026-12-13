using Microsoft.JSInterop;

namespace Client.Services;

public class ThemeService
{
    private const string DarkModeSettingKey = "IsDarkMode";

    private bool _isInitialized;
    
    private bool _isDarkMode;

    public bool IsDarkMode
    {
        get => _isDarkMode;
        set
        {
            if (_isDarkMode == value)
                return;

            _isDarkMode = value;
            ThemeChanged?.Invoke(this, EventArgs.Empty);
        }
    }
    
    public event EventHandler? ThemeChanged;

    private readonly ILocalStorageService _localStorage;

    public ThemeService(ILocalStorageService localStorage)
    {
        _localStorage = localStorage;
        ThemeChanged += OnThemeChanged;
    }

    public void Initialize(bool useDarkModeAsDefault = true)
    {
        if (!_isInitialized)
        { 
            IsDarkMode = _localStorage.GetItem<bool?>(DarkModeSettingKey) ?? useDarkModeAsDefault;
            
            _isInitialized = true;
        }
    }

    private void OnThemeChanged(object? sender, EventArgs e)
        => _localStorage.SetItem(DarkModeSettingKey, IsDarkMode);
}