using Microsoft.JSInterop;
using MyApp.Models;

namespace MyApp.Services;

/// <summary>
/// Modo claro/oscuro de la aplicacion. El tema se guarda en localStorage y se
/// aplica al documento con el atributo <c>data-bs-theme</c>, que es el que lee
/// Bootstrap 5.3. La paleta propia se define aparte, en <c>css/tokens.css</c>.
/// </summary>
public sealed class ThemeService(IJSRuntime jsRuntime) : IAsyncDisposable
{
    private const string ModulePath = "./js/theme.js";

    private IJSObjectReference? module;

    /// <summary>Tema activo. Cambia con <see cref="ToggleAsync"/>.</summary>
    public Theme Current { get; private set; } = Theme.Light;

    /// <summary>Notifica cada cambio de tema para que la interfaz se redibuje.</summary>
    public event Action? Changed;

    /// <summary>Lee el tema guardado y lo aplica al documento.</summary>
    public async Task InitializeAsync()
    {
        var themeModule = await GetModuleAsync();
        var value = await themeModule.InvokeAsync<string>("readTheme");

        Current = value == "dark" ? Theme.Dark : Theme.Light;

        await themeModule.InvokeVoidAsync("applyTheme", ToJs(Current));
    }

    /// <summary>Alterna entre claro y oscuro, lo aplica y lo persiste.</summary>
    public async Task ToggleAsync()
    {
        Current = Current == Theme.Dark ? Theme.Light : Theme.Dark;

        var themeModule = await GetModuleAsync();
        await themeModule.InvokeVoidAsync("applyTheme", ToJs(Current));
        await themeModule.InvokeVoidAsync("saveTheme", ToJs(Current));

        Changed?.Invoke();
    }

    private static string ToJs(Theme theme) => theme == Theme.Dark ? "dark" : "light";

    private async Task<IJSObjectReference> GetModuleAsync()
        => module ??= await jsRuntime.InvokeAsync<IJSObjectReference>("import", ModulePath);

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
