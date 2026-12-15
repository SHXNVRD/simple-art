using Client.Extensions;
using Client.Services;
using Client.Services.Fonts;
using Core.Shared;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

namespace Client;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        var services = builder.Services;
        
        builder.RootComponents.Add<App>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");
        
        services.AddScoped(_ => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
        services.AddMudServices();
        services.AddLocalStorageServices();
        services.AddScoped<IThemeService, ThemeService>();
        services.AddArtGenerators();

        await builder.Build().RunAsync();
    }
}