using System.Reflection;

namespace Client.Helpers;

public static class AppInfo
{
    public static string Version
    {
        get
        {
            var infoVersion = typeof(AppInfo).Assembly
                .GetCustomAttribute<AssemblyInformationalVersionAttribute>()
                ?.InformationalVersion;
            
            var cleanVersion = infoVersion?.Split('+')[0];
            
            return !string.IsNullOrEmpty(cleanVersion) ? $"v{cleanVersion}" : "unknown";
        }
    }

}