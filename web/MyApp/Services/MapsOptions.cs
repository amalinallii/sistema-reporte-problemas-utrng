namespace MyApp.Services;

/// <summary>
/// Configuración de Google Maps leída de wwwroot/appsettings.json.
/// </summary>
public sealed class MapsOptions
{
    public const string SectionName = "GoogleMaps";

    public string ApiKey { get; set; } = string.Empty;

    public static MapsOptions FromConfiguration(IConfiguration configuration)
    {
        var options = new MapsOptions();
        configuration.GetSection(SectionName).Bind(options);

        if (string.IsNullOrWhiteSpace(options.ApiKey))
        {
            throw new InvalidOperationException(
                $"Falta '{SectionName}:ApiKey' en wwwroot/appsettings.json. "
                + "Copia appsettings.example.json y define la clave de Google Maps.");
        }

        return options;
    }
}
