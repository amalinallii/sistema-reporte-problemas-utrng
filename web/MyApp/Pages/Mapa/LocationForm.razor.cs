using Microsoft.AspNetCore.Components;
using MyApp.Components.UI;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Pages.Mapa;

/// <summary>
/// Formulario para registrar una ubicacion a partir de un punto del mapa.
/// El mapa no vive aqui: recibe el punto y notifica cuando cambia.
/// </summary>
public partial class LocationForm : IDisposable
{
    [Inject]
    private LocationApiService Locations { get; set; } = default!;

    [Inject]
    private GeolocationService Geolocation { get; set; } = default!;

    [Inject]
    private ValidationService Validation { get; set; } = default!;

    private static readonly IReadOnlyList<SelectOption> areaTypeOptions = Enum
        .GetValues<AreaType>()
        .Select(areaType => new SelectOption
        {
            Value = areaType.ToString(),
            Label = areaType.ToString()
        })
        .ToList();

    /// <summary>Punto elegido en el mapa o con la ubicacion del navegador.</summary>
    [Parameter]
    public GeoPosition? Point { get; set; }

    /// <summary>Se dispara cuando cambia el punto seleccionado.</summary>
    [Parameter]
    public EventCallback<GeoPosition?> PointChanged { get; set; }

    /// <summary>Se dispara con la ubicacion creada por la API.</summary>
    [Parameter]
    public EventCallback<LocationModel> OnCreated { get; set; }

    private AreaType selectedAreaType = AreaType.Edificio;
    private string? description;
    private string? descriptionError;
    private string? formMessage;
    private bool isSaving;
    private bool isLocating;
    private bool disposed;

    private IReadOnlyList<SelectOption> AreaTypeOptions => areaTypeOptions;

    private static string FormatCoordinates(GeoPosition point)
        => $"{point.Latitude:0.######}, {point.Longitude:0.######}";

    private async Task UseMyLocationAsync()
    {
        if (isLocating || disposed)
        {
            return;
        }

        isLocating = true;
        formMessage = null;

        StateHasChanged();

        try
        {
            var position = await Geolocation.ReadAsync();

            if (disposed)
            {
                return;
            }

            if (position is null)
            {
                formMessage = Geolocation.LastError ?? "No se pudo obtener tu ubicación.";
                return;
            }

            var coordinateError = await Validation.ValidateCoordinatesAsync(
                position.Latitude,
                position.Longitude);

            if (coordinateError is not null)
            {
                formMessage = coordinateError;
                return;
            }

            await PointChanged.InvokeAsync(position);

            var accuracy = position.Accuracy is null
                ? string.Empty
                : $" Precisión aproximada: {Math.Round(position.Accuracy.Value)} m.";

            formMessage = $"Ubicación exacta obtenida.{accuracy}";
        }
        catch (Exception exception)
        {
            formMessage = $"No se pudo leer tu ubicación: {exception.Message}";
        }
        finally
        {
            isLocating = false;

            if (!disposed)
            {
                StateHasChanged();
            }
        }
    }

    private void OnAreaTypeChanged(string? value)
    {
        if (Enum.TryParse(value, out AreaType areaType))
        {
            selectedAreaType = areaType;
        }

        formMessage = null;
    }

    private void OnDescriptionChanged(string value)
    {
        description = value;
        descriptionError = null;
        formMessage = null;
    }

    private async Task ValidateDescriptionAsync()
    {
        descriptionError = await Validation.ValidateFieldAsync(new FieldValidationRequest
        {
            Type = "text",
            Label = "La descripción",
            Value = description,
            Rules = new FieldValidationRules { MaxLength = 500 }
        });
    }

    private async Task SaveAsync()
    {
        formMessage = null;

        await ValidateDescriptionAsync();

        if (descriptionError is not null)
        {
            return;
        }

        if (Point is null)
        {
            formMessage = "Elige un punto en el mapa antes de guardar.";
            return;
        }

        var coordinateError = await Validation.ValidateCoordinatesAsync(
            Point.Latitude,
            Point.Longitude);

        if (coordinateError is not null)
        {
            formMessage = coordinateError;
            return;
        }

        isSaving = true;

        try
        {
            var request = new CreateLocationRequest
            {
                AreaType = selectedAreaType,
                Latitude = (decimal)Point.Latitude,
                Longitude = (decimal)Point.Longitude,
                Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim()
            };

            var created = await Locations.CreateAsync(request);

            if (created is not null)
            {
                await OnCreated.InvokeAsync(created);
            }

            description = null;
            descriptionError = null;
            formMessage = "Ubicación guardada.";
        }
        catch (ApiRequestException exception)
        {
            formMessage = exception.Message;
            descriptionError = exception.GetFieldError("Description") ?? descriptionError;
        }
        catch (HttpRequestException)
        {
            formMessage = "No se pudo guardar la ubicación: no se pudo conectar con el servidor.";
        }
        catch (Exception exception)
        {
            formMessage = $"No se pudo guardar la ubicación: {exception.Message}";
        }
        finally
        {
            isSaving = false;
        }
    }

    public void Dispose()
    {
        disposed = true;
    }
}
