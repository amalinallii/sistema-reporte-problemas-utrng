using System.Diagnostics.CodeAnalysis;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Components.UI;

public partial class Input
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

    /// <summary>Tipo del input: text, email, tel, password, number...</summary>
    [Parameter]
    public string Type { get; set; } = "text";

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

    /// <summary>Icono opcional dentro del campo, antes del texto.</summary>
    [Parameter]
    public UiIcon? Icon { get; set; }

    /// <summary>
    /// Identificador del input. Si no se indica se genera uno, para que el
    /// <c>label</c> siempre quede asociado.
    /// </summary>
    [Parameter]
    public string? Id { get; set; }

    private string FieldId { get; set; } = string.Empty;

    /// <summary>Primer mensaje de validacion del EditContext, si el campo esta en un formulario.</summary>
    private string? FormErrorText =>
        IsInsideForm ? EditContext.GetValidationMessages(FieldIdentifier).FirstOrDefault() : null;

    private string? DisplayError => ErrorText ?? FormErrorText;

    private bool IsInsideForm => EditContext is not null && ValueExpression is not null;

    private string? AriaInvalid => DisplayError is null ? null : "true";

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
        FieldId = Id ?? $"ui-input-{Guid.NewGuid():N}";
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
