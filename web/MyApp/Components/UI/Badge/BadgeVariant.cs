namespace MyApp.Components.UI;

/// <summary>Variante visual de <see cref="Badge"/>.</summary>
public enum BadgeVariant
{
    /// <summary>Confirmado, resuelto, disponible.</summary>
    Success,

    /// <summary>Revisar, pendiente de atencion.</summary>
    Warning,

    /// <summary>Error, rechazado, vencido.</summary>
    Danger,

    /// <summary>Informativo, en proceso.</summary>
    Info,
}