using Microsoft.AspNetCore.Components;
using MyApp.Models;
using MyApp.Services;

namespace MyApp.Pages.Reportar;

/// <summary>
/// Pagina de creacion de reportes. Orquesta el estado del formulario
/// (<see cref="ReportFormState"/>), la carga de catalogos y el envio; el
/// marcado de cada paso vive en sus propios componentes.
/// </summary>
public partial class Reportar : IAsyncDisposable
{
    private const int ToastTimeoutMs = 6000;

    [Inject]
    private LocationApiService Locations { get; set; } = default!;

    [Inject]
    private ProblemTypeApiService ProblemTypes { get; set; } = default!;

    [Inject]
    private ReportSubmissionService Submission { get; set; } = default!;

    [Inject]
    private ValidationService Validation { get; set; } = default!;

    private ReportFormState state = default!;

    private CancellationTokenSource? submitCancellation;
    private CancellationTokenSource? toastCancellation;

    private bool isLoading;
    private bool isSaving;
    private bool disposed;
    private string? catalogError;
    private string? savingMessage;
    private string? toastMessage;

    protected override async Task OnInitializedAsync()
    {
        state = new ReportFormState(Validation);

        await LoadCatalogAsync();
    }

    private async Task LoadCatalogAsync()
    {
        isLoading = true;
        catalogError = null;

        try
        {
            var locationsTask = Locations.GetAllAsync();
            var problemTypesTask = ProblemTypes.GetAllAsync();

            await Task.WhenAll(locationsTask, problemTypesTask);

            state.SetCatalog(await locationsTask, await problemTypesTask);
        }
        catch (ApiRequestException exception)
        {
            catalogError = exception.Message;
        }
        catch (HttpRequestException)
        {
            catalogError = "No se pudieron cargar los catálogos: no se pudo conectar con el servidor.";
        }
        catch (Exception exception)
        {
            catalogError = $"No se pudieron cargar los catálogos: {exception.Message}";
        }
        finally
        {
            isLoading = false;
        }
    }

    private Task OnLocationChanged(string? value) => state.ChangeLocationAsync(value);

    private Task OnProblemTypeChanged(string? value) => state.ChangeProblemTypeAsync(value);

    private void OnDescriptionChanged(string value) => state.ChangeDescription(value);

    private Task OnDescriptionBlur() => state.ValidateDescriptionAsync();

    private void OnPositionChanged(GeoPosition? position) => state.Position = position;

    private void OnPhotosChanged(IReadOnlyList<PhotoAttachment> photos)
        => state.ChangePhotos(photos);

    private async Task SubmitAsync()
    {
        if (isSaving || disposed)
        {
            return;
        }

        state.FormError = null;

        if (!await state.ValidateAsync())
        {
            return;
        }

        var request = state.BuildRequest();

        if (request is null)
        {
            state.FormError = "Selecciona el edificio y la categoría del problema.";
            return;
        }

        submitCancellation = new CancellationTokenSource();
        isSaving = true;
        savingMessage = "Preparando el envío...";
        ClearToast();

        try
        {
            var progress = new Progress<ReportSubmissionProgress>(OnProgress);
            var result = await Submission.SubmitAsync(
                request,
                progress,
                submitCancellation.Token);

            if (disposed)
            {
                return;
            }

            if (result.Success)
            {
                var ticket = result.Report?.TicketNumber;

                state.Reset();
                ShowToast(ticket is null or 0
                    ? "El reporte se registró correctamente."
                    : $"El reporte #{ticket} se registró correctamente.");

                return;
            }

            state.ApplyServerErrors(result);
            state.FormError = result.ErrorMessage ?? "No se pudo registrar el reporte.";
        }
        catch (OperationCanceledException)
        {
            // La pagina se cerro mientras se enviaba: no hay nada que mostrar.
        }
        finally
        {
            isSaving = false;
            savingMessage = null;

            submitCancellation?.Dispose();
            submitCancellation = null;

            if (!disposed)
            {
                StateHasChanged();
            }
        }
    }

    private void OnProgress(ReportSubmissionProgress progress)
    {
        if (disposed)
        {
            return;
        }

        _ = InvokeAsync(() =>
        {
            if (disposed)
            {
                return;
            }

            savingMessage = progress.Message;
            StateHasChanged();
        });
    }

    private void ShowToast(string message)
    {
        toastCancellation?.Cancel();
        toastCancellation?.Dispose();
        toastCancellation = new CancellationTokenSource();

        toastMessage = message;

        _ = HideToastAsync(toastCancellation.Token);
    }

    private async Task HideToastAsync(CancellationToken cancellationToken)
    {
        try
        {
            await Task.Delay(ToastTimeoutMs, cancellationToken);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (disposed)
        {
            return;
        }

        await InvokeAsync(() =>
        {
            toastMessage = null;
            StateHasChanged();
        });
    }

    private void CloseToast() => ClearToast();

    private void ClearToast()
    {
        toastCancellation?.Cancel();
        toastCancellation?.Dispose();
        toastCancellation = null;
        toastMessage = null;
    }

    public ValueTask DisposeAsync()
    {
        disposed = true;

        toastCancellation?.Cancel();
        toastCancellation?.Dispose();
        toastCancellation = null;

        submitCancellation?.Cancel();
        submitCancellation?.Dispose();
        submitCancellation = null;

        return ValueTask.CompletedTask;
    }
}
