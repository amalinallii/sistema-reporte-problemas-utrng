using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace MyApp.Services;

/// <summary>
/// Lee las respuestas de la API y convierte los errores HTTP en
/// <see cref="ApiRequestException"/> con el mensaje que manda el servidor.
/// </summary>
public static class ApiResponse
{
    public static async Task<T?> ReadAsync<T>(
        HttpResponseMessage response,
        CancellationToken cancellationToken = default)
    {
        if (!response.IsSuccessStatusCode)
        {
            var error = await ReadErrorAsync(response, cancellationToken);

            throw new ApiRequestException(
                response.StatusCode,
                error.Message,
                error.TraceId,
                error.Errors);
        }

        if (response.StatusCode == HttpStatusCode.NoContent
            || response.Content.Headers.ContentLength == 0)
        {
            return default;
        }

        return await response.Content.ReadFromJsonAsync<T>(cancellationToken);
    }

    private static async Task<ApiError> ReadErrorAsync(
        HttpResponseMessage response,
        CancellationToken cancellationToken)
    {
        var fallback = $"Error {(int)response.StatusCode} ({response.ReasonPhrase}).";

        if (response.Content is null)
        {
            return new ApiError(fallback, null, null);
        }

        try
        {
            var body = await response.Content.ReadAsStringAsync(cancellationToken);

            if (string.IsNullOrWhiteSpace(body))
            {
                return new ApiError(fallback, null, null);
            }

            using var json = JsonDocument.Parse(body);

            var root = json.RootElement;

            var traceId = TryGetProperty(root, "traceId", out var trace)
                ? trace.GetString()
                : null;

            var errors = ReadFieldErrors(root);

            if (TryGetProperty(root, "message", out var message)
                && message.ValueKind == JsonValueKind.String
                && !string.IsNullOrWhiteSpace(message.GetString()))
            {
                return new ApiError(message.GetString()!, traceId, errors);
            }

            var firstFieldError = errors?.Values
                .SelectMany(values => values)
                .FirstOrDefault();

            if (!string.IsNullOrWhiteSpace(firstFieldError))
            {
                return new ApiError(firstFieldError, traceId, errors);
            }

            if (TryGetProperty(root, "detail", out var detail)
                && detail.ValueKind == JsonValueKind.String
                && !string.IsNullOrWhiteSpace(detail.GetString()))
            {
                return new ApiError(detail.GetString()!, traceId, errors);
            }

            if (TryGetProperty(root, "title", out var title)
                && title.ValueKind == JsonValueKind.String
                && !string.IsNullOrWhiteSpace(title.GetString()))
            {
                return new ApiError(title.GetString()!, traceId, errors);
            }

            return new ApiError(fallback, traceId, errors);
        }
        catch (JsonException)
        {
            // La respuesta no era JSON; se usa el mensaje generico.
        }

        return new ApiError(fallback, null, null);
    }

    private static Dictionary<string, string[]>? ReadFieldErrors(JsonElement root)
    {
        if (!TryGetProperty(root, "errors", out var errors)
            || errors.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        var result = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase);

        foreach (var field in errors.EnumerateObject())
        {
            var messages = ReadMessages(field.Value);

            if (messages.Length > 0)
            {
                result[field.Name] = messages;
            }
        }

        return result.Count == 0 ? null : result;
    }

    private static string[] ReadMessages(JsonElement value)
        => value.ValueKind switch
        {
            JsonValueKind.Array => value.EnumerateArray()
                .Select(item => item.GetString() ?? string.Empty)
                .Where(message => !string.IsNullOrWhiteSpace(message))
                .ToArray(),
            JsonValueKind.String => [value.GetString() ?? string.Empty],
            _ => []
        };

    private static bool TryGetProperty(JsonElement root, string name, out JsonElement value)
    {
        if (root.TryGetProperty(name, out value))
        {
            return true;
        }

        foreach (var property in root.EnumerateObject())
        {
            if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }

        value = default;
        return false;
    }

    private sealed record ApiError(
        string Message,
        string? TraceId,
        IReadOnlyDictionary<string, string[]>? Errors);
}
