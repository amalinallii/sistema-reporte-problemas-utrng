namespace MyApp.Components.UI;

/// <summary>Variante visual de <see cref="Toast"/>.</summary>
public enum ToastVariant
{
    /// <summary>Operacion confirmada.</summary>
    Success,
    /// <summary>Aviso informative.</summary>
    Info,
    /// <summary>Algo requiere atencion pero no es un error.</summary>
    Warning,
    /// <summary>La operacion fallo.</summary>
    Danger,
}