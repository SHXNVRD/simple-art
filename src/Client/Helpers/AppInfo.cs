namespace Client.Helpers;

public static class AppInfo
{
    public static string Version
    {
        get
        {
            var version = typeof(AppInfo).Assembly.GetName().Version?.ToString();
            return version is not null ? $"v{version}" : "unknown";
        }
    }

}