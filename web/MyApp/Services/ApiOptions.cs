namespace MyApp.Services;

/// <summary>
/// Dirección de la API leída de wwwroot/appsettings.json.
/// </summary>
public sealed class ApiOptions
{
    public const string SectionName = "Api";

    public string BaseUrl { get; set; } = string.Empty;

    public static ApiOptions FromConfiguration(IConfiguration configuration)
    {
        var options = new ApiOptions();
        configuration.GetSection(SectionName).Bind(options);

        if (string.IsNullOrWhiteSpace(options.BaseUrl))
        {
            throw new InvalidOperationException(
                $"Falta '{SectionName}:BaseUrl' en wwwroot/appsettings.json. "
                + "Copia appsettings.example.json y define la URL de la API.");
        }

        return options;
    }
}
