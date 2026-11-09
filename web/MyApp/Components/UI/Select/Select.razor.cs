using Microsoft.AspNetCore.Components;

namespace MyApp.Components.UI;

public sealed class SelectOption
{
    public string Value { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public bool Disabled { get; set; }
}

public sealed class SelectOptionGroup
{
    public string Label { get; set; } = string.Empty;
    public IEnumerable<SelectOption> Options { get; set; } = [];
}

public partial class Select
{
    [Parameter]
    public string? Label { get; set; }

    [Parameter]
    public string? Placeholder { get; set; }

    [Parameter]
    public bool Disabled { get; set; }

    [Parameter]
    public bool Required { get; set; }

    [Parameter]
    public string? Value { get; set; }

    [Parameter]
    public EventCallback<string?> ValueChanged { get; set; }

    [Parameter]
    public IEnumerable<SelectOption> Options { get; set; } = [];

    [Parameter]
    public IEnumerable<SelectOptionGroup> Groups { get; set; } = [];

    [Parameter]
    public string? Hint { get; set; }

    [Parameter]
    public string? ErrorText { get; set; }

    [Parameter]
    public string? Id { get; set; }

    private string FieldId { get; set; } = string.Empty;

    private string? DisplayError => ErrorText;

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
        FieldId = Id ?? $"ui-select-{Guid.NewGuid():N}";
    }

    private async Task OnChange(ChangeEventArgs args)
    {
        Value = args.Value?.ToString();
        await ValueChanged.InvokeAsync(Value);
    }
}
