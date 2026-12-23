using System.IO;

namespace SeoBrowser;

internal static class AppPaths
{
    public static string DataDirectory
    {
        get
        {
            if (File.Exists(Path.Combine(AppContext.BaseDirectory, "installed.marker")))
            {
                return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SeoBrowser", "Data");
            }

            return Path.Combine(AppContext.BaseDirectory, "Data");
        }
    }
}
