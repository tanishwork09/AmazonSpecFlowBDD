using System.Text.Json;
using AmazonSpecFlowBDD.Models;

namespace AmazonSpecFlowBDD.Utilities;

public static class ConfigReader
{
    private static readonly Lazy<AppSettings> LazySettings = new(LoadSettings);

    public static AppSettings Settings => LazySettings.Value;

    public static string GetOutputPath(string relativePath)
    {
        string normalized = relativePath.Replace('/', Path.DirectorySeparatorChar);
        return Path.Combine(AppContext.BaseDirectory, normalized);
    }

    private static AppSettings LoadSettings()
    {
        string configPath = Path.Combine(AppContext.BaseDirectory, "Config", "appsettings.json");

        if (!File.Exists(configPath))
        {
            throw new FileNotFoundException(
                $"Configuration file was not found: {configPath}. " +
                "Check CopyToOutputDirectory in the .csproj file.");
        }

        string json = File.ReadAllText(configPath);
        AppSettings? settings = JsonSerializer.Deserialize<AppSettings>(json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return settings ?? throw new InvalidOperationException("appsettings.json could not be read.");
    }
}
