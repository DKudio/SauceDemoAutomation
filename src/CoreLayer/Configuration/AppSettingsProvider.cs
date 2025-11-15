using System.Text.Json;
using System.Text.Json.Serialization;

namespace CoreLayer.Configuration;

public static class AppSettingsProvider
{
    private static readonly Lazy<AppSettings> _settings = new(LoadSettings);

    public static AppSettings Settings => _settings.Value;

    private static AppSettings LoadSettings()
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Configuration file not found at {filePath}");
        }

        var json = File.ReadAllText(filePath);

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };
        options.Converters.Add(new JsonStringEnumConverter());

        var settings = JsonSerializer.Deserialize<AppSettings>(json, options);

        return settings ?? new AppSettings();
    }
}
