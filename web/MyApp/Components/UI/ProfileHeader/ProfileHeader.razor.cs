using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class ProfileHeader
{
    /// <summary>Nombre de la persona.</summary>
    [Parameter]
    public string Name { get; set; } = string.Empty;

    /// <summary>Bajo el nombre: rol, area o estado.</summary>
    [Parameter]
    public string? Subtitle { get; set; }

    /// <summary>Identificador secundario, con icono de documento.</summary>
    [Parameter]
    public string? SecondaryId { get; set; }

    /// <summary>Especialidad o dato tecnico, con icono de herramienta.</summary>
    [Parameter]
    public string? Specialty { get; set; }

    /// <summary>Imagen de avatar. Sin ella se usan las iniciales.</summary>
    [Parameter]
    public string? AvatarUrl { get; set; }

    /// <summary>Texto alternativo del avatar. Vacio porque el nombre ya esta al lado.</summary>
    [Parameter]
    public string AvatarAlt { get; set; } = string.Empty;

    /// <summary>Iniciales a mostrar. Si no se indican se sacan del nombre.</summary>
    [Parameter]
    public string? Initials { get; set; }

    /// <summary>Acciones a la derecha, por ejemplo editar o cerrar sesion.</summary>
    [Parameter]
    public RenderFragment? Actions { get; set; }

    private string InitialsText => !string.IsNullOrWhiteSpace(Initials)
        ? Initials
        : DeriveInitials(Name);

    /// <summary>Primera letra de la primera y de la ultima palabra.</summary>
    private static string DeriveInitials(string name)
    {
        var words = name.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        return words.Length switch
        {
            0 => string.Empty,
            1 => words[0][..1].ToUpperInvariant(),
            _ => $"{words[0][..1]}{words[^1][..1]}".ToUpperInvariant(),
        };
    }
}
