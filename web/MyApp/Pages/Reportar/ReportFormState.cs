using MyApp.Components.UI;
using MyApp.Helpers;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Pages.Reportar;

/// <summary>
/// Estado y validacion del formulario de creacion de reportes. No conoce
/// componentes ni navegacion: solo los datos, los catalogos y las reglas.
/// </summary>
public sealed class ReportFormState(ValidationService validation)
{
    private readonly List<LocationModel> locations = [];
    private readonly List<ProblemTypeModel> problemTypes = [];

    public IReadOnlyList<LocationModel> Locations => locations;

    public IReadOnlyList<ProblemTypeModel> ProblemTypes => problemTypes;

    public IReadOnlyList<SelectOption> LocationOptions { get; private set; } = [];

    public IReadOnlyList<SelectOptionGroup> ProblemTypeGroups { get; private set; } = [];

    public string? LocationValue { get; set; }

    public string? ProblemTypeValue { get; set; }

    public string Description { get; set; } = string.Empty;

    public IReadOnlyList<PhotoAttachment> Photos { get; set; } = [];

    public GeoPosition? Position { get; set; }

    public string? LocationError { get; private set; }

    public string? ProblemError { get; private set; }

    public string? DescriptionError { get; private set; }

    public string? PhotoError { get; private set; }

    public string? FormError { get; set; }

    public bool HasErrors =>
        LocationError is not null
        || ProblemError is not null
        || DescriptionError is not null
        || PhotoError is not null;

    public LocationModel? SelectedLocation => Guid.TryParse(LocationValue, out var id)
        ? locations.FirstOrDefault(location => location.Id == id)
        : null;

    public void SetCatalog(
        IEnumerable<LocationModel> locationItems,
        IEnumerable<ProblemTypeModel> problemTypeItems)
    {
        locations.Clear();
        locations.AddRange(locationItems.OrderBy(location => location.Description));

        problemTypes.Clear();
        problemTypes.AddRange(problemTypeItems);

        LocationOptions = locations
            .Select(location => new SelectOption
            {
                Value = location.Id.ToString(),
                Label = LocationFormatting.Label(location)
            })
            .ToList();

        ProblemTypeGroups = problemTypes
            .GroupBy(problemType => problemType.SpecialtyName)
            .Select(group => new SelectOptionGroup
            {
                Label = group.Key,
                Options = group
                    .Select(problemType => new SelectOption
                    {
                        Value = problemType.Id.ToString(),
                        Label = problemType.Name
                    })
                    .ToList()
            })
            .ToList();
    }

    public async Task ChangeLocationAsync(string? value)
    {
        LocationValue = value;
        FormError = null;

        await ValidateLocationAsync();
    }

    public async Task ChangeProblemTypeAsync(string? value)
    {
        ProblemTypeValue = value;
        FormError = null;

        await ValidateProblemTypeAsync();
    }

    public void ChangeDescription(string value)
    {
        Description = value;
        DescriptionError = null;
        FormError = null;
    }

    public void ChangePhotos(IReadOnlyList<PhotoAttachment> photos)
    {
        Photos = photos;
        PhotoError = null;
        FormError = null;
    }

    public async Task ValidateLocationAsync()
    {
        LocationError = await validation.ValidateFieldAsync(new FieldValidationRequest
        {
            Type = "select",
            Label = "El edificio o área",
            Value = LocationValue,
            Rules = new FieldValidationRules { Required = true }
        });
    }

    public async Task ValidateProblemTypeAsync()
    {
        ProblemError = await validation.ValidateFieldAsync(new FieldValidationRequest
        {
            Type = "select",
            Label = "La categoría del problema",
            Value = ProblemTypeValue,
            Rules = new FieldValidationRules { Required = true }
        });
    }

    public async Task ValidateDescriptionAsync()
    {
        DescriptionError = await validation.ValidateFieldAsync(new FieldValidationRequest
        {
            Type = "textarea",
            Label = "La descripción",
            Value = Description,
            Rules = new FieldValidationRules
            {
                Required = true,
                MinLength = ReportLimits.DescriptionMinLength,
                MaxLength = ReportLimits.DescriptionMaxLength
            }
        });
    }

    public void ValidatePhotos()
    {
        PhotoError = Photos.Count == 0
            ? "Adjunta al menos una fotografía."
            : null;
    }

    public async Task<bool> ValidateAsync()
    {
        await ValidateLocationAsync();
        await ValidateProblemTypeAsync();
        await ValidateDescriptionAsync();
        ValidatePhotos();

        return !HasErrors;
    }

    public void ApplyServerErrors(ReportSubmissionResult result)
    {
        LocationError = result.GetFieldError("LocationId") ?? LocationError;
        ProblemError = result.GetFieldError("ProblemTypeId") ?? ProblemError;
        DescriptionError = result.GetFieldError("Description") ?? DescriptionError;
        PhotoError = result.GetFieldError("Photos")
            ?? result.GetFieldError("file")
            ?? PhotoError;
    }

    public ReportSubmissionRequest? BuildRequest()
    {
        if (!Guid.TryParse(LocationValue, out var locationId)
            || !Guid.TryParse(ProblemTypeValue, out var problemTypeId))
        {
            return null;
        }

        return new ReportSubmissionRequest
        {
            LocationId = locationId,
            ProblemTypeId = problemTypeId,
            Description = Description.Trim(),
            Photos = Photos
        };
    }

    public void Reset()
    {
        LocationValue = null;
        ProblemTypeValue = null;
        Description = string.Empty;
        Photos = [];
        Position = null;

        LocationError = null;
        ProblemError = null;
        DescriptionError = null;
        PhotoError = null;
        FormError = null;
    }
}
