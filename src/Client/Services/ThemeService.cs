using Microsoft.JSInterop;
using MudBlazor;

namespace Client.Services;

public class ThemeService : IThemeService
{
    public MudTheme Default { get; } = new()
    {
        PaletteLight = new PaletteLight
        {
            Surface = "#f5f5f5"
        },
        Typography = new Typography
        {
            H3 = new H3Typography
            {
                FontWeight = "700"
            },
            H5 = new H4Typography
            {
                FontWeight = "700"
            }
        }
    };
    
    private const string DarkModeSettingKey = "IsDarkMode";

    private bool _isInitialized;

    public bool IsDarkMode
    {
        get;
        set
        {
            if (field == value)
                return;

            field = value;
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