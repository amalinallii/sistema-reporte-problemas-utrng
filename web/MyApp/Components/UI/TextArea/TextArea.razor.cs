using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace MyApp.Components.UI;

public partial class TextArea
{
    /// <summary>Etiqueta visible. Sin ella el campo no tiene nombre accesible.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Texto de ayuda bajo el campo.</summary>
    [Parameter]
    public string? Hint { get; set; }

    /// <summary>Texto de ejemplo cuando el campo esta vacio.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>Filas visibles del area de texto.</summary>
    [Parameter]
    public int Rows { get; set; } = 4;

    /// <summary>Deshabilita el campo.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Marca el campo como obligatorio en el HTML.</summary>
    [Parameter]
    public bool Required { get; set; }

    /// <summary>
    /// Error calculado fuera del EditContext, por ejemplo por un validador
    /// de JavaScript. Tiene prioridad sobre el mensaje de DataAnnotations.
    /// </summary>
    [Parameter]
    public string? ErrorText { get; set; }

    /// <summary>Se dispara al perder el foco, despues de notificar al EditContext.</summary>
    [Parameter]
    public EventCallback OnBlur { get; set; }

    /// <summary>Identificador del campo. Si no se indica se genera uno.</summary>
    [Parameter]
    public string? Id { get; set; }

    /// <summary>Minimo de caracteres. Se usa para el contador y el color de validez.</summary>
    [Parameter]
    public int? MinLength { get; set; }

    /// <summary>Maximo de caracteres. Se aplica al atributo maxlength.</summary>
    [Parameter]
    public int? MaxLength { get; set; }

    /// <summary>Muestra el contador de caracteres en la cabecera.</summary>
    [Parameter]
    public bool ShowCounter { get; set; }

    private string FieldId { get; set; } = string.Empty;

    private string? FormErrorText =>
        IsInsideForm ? EditContext.GetValidationMessages(FieldIdentifier).FirstOrDefault() : null;

    private string? DisplayError => ErrorText ?? FormErrorText;

    private bool IsInsideForm => EditContext is not null && ValueExpression is not null;

    private string? AriaInvalid => DisplayError is null ? null : "true";

    private int CurrentLength => CurrentValue?.Length ?? 0;

    private bool CounterIsValid => MinLength is null || CurrentLength >= MinLength.Value;

    private string CounterText => MinLength is int min
        ? $"{CurrentLength} / {min} min"
        : MaxLength is int max
            ? $"{CurrentLength} / {max}"
            : CurrentLength.ToString();

    private string? DescribedBy
    {
        get
        {
            if (Hint is null && DisplayError is null)
            {
                return null;
            }

            return Hint is null
                ? $"{FieldId}-error"
                : DisplayError is null
                    ? $"{FieldId}-hint"
                    : $"{FieldId}-hint {FieldId}-error";
        }
    }

    protected override void OnInitialized()
    {
        FieldId = Id ?? $"ui-textarea-{Guid.NewGuid():N}";
    }

    protected override bool TryParseValueFromString(
        string? value,
        [MaybeNullWhen(false)] out string result,
        [NotNullWhen(false)] out string? validationErrorMessage)
    {
        result = value ?? string.Empty;
        validationErrorMessage = null;
        return true;
    }

    private async Task HandleBlur()
    {
        if (IsInsideForm)
        {
            EditContext.NotifyFieldChanged(FieldIdentifier);
        }

        if (OnBlur.HasDelegate)
        {
            await OnBlur.InvokeAsync();
        }
    }
}
