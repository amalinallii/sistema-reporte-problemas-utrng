using System.Text.Json;
using Microsoft.JSInterop;

namespace MyApp.Services;

/// <summary>
/// Acceso a localStorage del navegador. Guarda y lee cadenas, y ofrece
/// ayudantes tipados que serializan JSON en C#.
/// </summary>
public sealed class LocalStorageService(IJSRuntime jsRuntime) : IAsyncDisposable
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private IJSObjectReference? module;

    /// <summary>Lee una clave como cadena, o null si no existe.</summary>
    public async Task<string?> GetAsync(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        var storage = await GetModuleAsync();
        return await storage.InvokeAsync<string?>("getItem", key);
    }

    /// <summary>Guarda una cadena bajo la clave indicada.</summary>
    public async Task SetAsync(string key, string value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);
        ArgumentNullException.ThrowIfNull(value);

        var storage = await GetModuleAsync();
        await storage.InvokeVoidAsync("setItem", key, value);
    }

    /// <summary>Elimina una clave. No falla si no existía.</summary>
    public async Task RemoveAsync(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        var storage = await GetModuleAsync();
        await storage.InvokeVoidAsync("removeItem", key);
    }

    /// <summary>Indica si la clave existe.</summary>
    public async Task<bool> ContainsAsync(string key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(key);

        var storage = await GetModuleAsync();
        return await storage.InvokeAsync<bool>("hasItem", key);
    }

    /// <summary>Devuelve todas las claves guardadas para este origen.</summary>
    public async Task<IReadOnlyList<string>> GetKeysAsync()
    {
        var storage = await GetModuleAsync();
        var keys = await storage.InvokeAsync<string[]>("keys");

        return keys ?? [];
    }

    /// <summary>Borra todas las claves del origen. Usar con cuidado.</summary>
    public async Task ClearAsync()
    {
        var storage = await GetModuleAsync();
        await storage.InvokeVoidAsync("clear");
    }

    /// <summary>
    /// Lee una clave y deserializa su JSON. Devuelve el valor por defecto de
    /// <typeparamref name="T"/> si la clave no existe.
    /// </summary>
    public async Task<T?> GetJsonAsync<T>(string key)
    {
        var json = await GetAsync(key);

        return string.IsNullOrWhiteSpace(json)
            ? default
            : JsonSerializer.Deserialize<T>(json, JsonOptions);
    }

    /// <summary>Serializa un valor a JSON y lo guarda.</summary>
    public async Task SetJsonAsync<T>(string key, T value)
    {
        ArgumentNullException.ThrowIfNull(value);

        await SetAsync(key, JsonSerializer.Serialize(value, JsonOptions));
    }

    private async Task<IJSObjectReference> GetModuleAsync()
        => module ??= await jsRuntime.InvokeAsync<IJSObjectReference>("import", "./js/storage.js");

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
