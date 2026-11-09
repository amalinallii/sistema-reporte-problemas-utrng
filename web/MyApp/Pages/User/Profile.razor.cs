using System.Globalization;
using Microsoft.AspNetCore.Components;
using MyApp.Contracts.Services;
using MyApp.Models.Auth;

namespace MyApp.Pages.User;

public partial class Profile
{
   
    [Inject] private IAuthClientService AuthClient { get; set; } = default!;

    private CurrentUser? usuario;
    private bool cargando = true;
    private bool editandoTelefono;
    private bool guardandoTelefono;
    private string telefonoEditado = "";
    private string? errorTelefono;

    private string NombreVisible
    {
        get
        {
            
            string nombre = (usuario?.Name ?? "").Replace("\uFFFD", "").Trim();

            if (nombre.Length > 0 && nombre == nombre.ToUpperInvariant())
            {
                return CultureInfo.InvariantCulture.TextInfo.ToTitleCase(nombre.ToLowerInvariant());
            }

            return nombre;
        }
    }

    private string Iniciales
    {
        get
        {
            var palabras = NombreVisible
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Where(p => p.Length > 0 && char.IsLetter(p[0]))
                .ToList();

            if (palabras.Count == 0)
            {
                return "?";
            }

            char nombreInicial = palabras[0][0];
            char apellidoInicial;

            if (palabras.Count == 4)
            {
                apellidoInicial = palabras[2][0];
            }
            else if (palabras.Count == 3)
            {
                apellidoInicial = palabras[1][0];
            }
            else if (palabras.Count == 2)
            {
                apellidoInicial = palabras[1][0];
            }
            else
            {
                apellidoInicial = nombreInicial;
            }

            return $"{nombreInicial}{apellidoInicial}".ToUpperInvariant();
        }
    }
    private string Telefono
    {
        get
        {
            string? telefono = usuario?.PhoneNumber;
            return string.IsNullOrWhiteSpace(telefono) ? "No registrado" : telefono;
        }
    }

    private string Rol => usuario?.Role switch
    {
        Roles.Admin => "Administrador",
        Roles.Maintainer => "Mantenimiento",
        Roles.User => "Usuario",
        _ => "Sin rol"
    };

    private string FechaAlta
    {
        get
        {
            if (usuario is null)
            {
                return "";
            }

            DateTime fecha = usuario.CreatedAt.ToLocalTime();
            return $"{Meses[fecha.Month - 1]} {fecha.Year}";
        }
    }

    protected override async Task OnInitializedAsync()
    {
        usuario = await AuthClient.GetCurrentUserAsync();
        cargando = false;
    }
    private static readonly string[] Meses =
   {
        "Enero", "Febrero", "Marzo", "Abril", "Mayo", "Junio",
        "Julio", "Agosto", "Septiembre", "Octubre", "Noviembre", "Diciembre"
    };

    private void EditarTelefono()
    {
        telefonoEditado = usuario?.PhoneNumber ?? "";
        errorTelefono = null;
        editandoTelefono = true;
    }

    private void OnPhoneChanged(string value)
    {
        telefonoEditado = value ?? string.Empty;
        errorTelefono = null;
    }

    private void CancelarTelefono()
    {
        editandoTelefono = false;
        errorTelefono = null;
    }

    private async Task GuardarTelefonoAsync()
    {
        if (usuario is null)
        {
            return;
        }

        guardandoTelefono = true;
        errorTelefono = null;

        string? telefono = string.IsNullOrWhiteSpace(telefonoEditado) ? null : telefonoEditado.Trim();
        string? error = await AuthClient.UpdatePhoneAsync(telefono);

        if (error is null)
        {
            usuario = usuario with { PhoneNumber = telefono };
            editandoTelefono = false;
        }
        else
        {
            errorTelefono = error;
        }

        guardandoTelefono = false;
    }

}
