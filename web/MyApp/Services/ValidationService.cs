using System.Text.Json.Serialization;
using Microsoft.JSInterop;

namespace MyApp.Services;

/// <summary>
/// Validacion de campos en el navegador. Las reglas y los mensajes viven en
/// <c>wwwroot/js/validation.js</c>; este servicio solo hace la interoperabilidad.
/// </summary>
public sealed class ValidationService(IJSRuntime jsRuntime) : IAsyncDisposable
{
    private IJSObjectReference? module;

    public async Task<string?> ValidateFieldAsync(FieldValidationRequest request)
    {
        var validation = await GetModuleAsync();

        return await validation.InvokeAsync<string?>("validateField", request);
    }

    public async Task<string?> ValidateFileAsync(string elementId, FileValidationRequest request)
    {
        var validation = await GetModuleAsync();

        return await validation.InvokeAsync<string?>("validateFile", elementId, request);
    }

    public async Task<string?> ValidateCoordinatesAsync(double? latitude, double? longitude)
    {
        var validation = await GetModuleAsync();

        return await validation.InvokeAsync<string?>(
            "validateCoordinates",
            latitude,
            longitude,
            new { label = "La ubicación" });
    }

    private async Task<IJSObjectReference> GetModuleAsync()
        => module ??= await jsRuntime.InvokeAsync<IJSObjectReference>(
            "import", "./js/validation.js");

    public async ValueTask DisposeAsync()
    {
        if (module is null)
        {
            return;
        }

        try
        {
            await module.DisposeAsync();
        }
        catch (JSDisconnectedException)
        {
            // El circuito ya no existe; nada que liberar.
        }

        module = null;
    }
}

public sealed class FieldValidationRequest
{
    [JsonPropertyName("type")]
    public string Type { get; init; } = "text";

    [JsonPropertyName("value")]
    public string? Value { get; init; }

    [JsonPropertyName("label")]
    public string Label { get; init; } = "El campo";

    [JsonPropertyName("rules")]
    public FieldValidationRules Rules { get; init; } = new();
}

public sealed class FieldValidationRules
{
    [JsonPropertyName("required")]
    public bool Required { get; init; }

    [JsonPropertyName("minLength")]
    public int? MinLength { get; init; }

    [JsonPropertyName("maxLength")]
    public int? MaxLength { get; init; }

    [JsonPropertyName("min")]
    public double? Min { get; init; }

    [JsonPropertyName("max")]
    public double? Max { get; init; }

    [JsonPropertyName("pattern")]
    public string? Pattern { get; init; }
}

public sealed class FileValidationRequest
{
    [JsonPropertyName("label")]
    public string Label { get; init; } = "El archivo";

    [JsonPropertyName("required")]
    public bool Required { get; init; }

    [JsonPropertyName("maxBytes")]
    public long? MaxBytes { get; init; }

    [JsonPropertyName("accept")]
    public string[]? Accept { get; init; }
}
