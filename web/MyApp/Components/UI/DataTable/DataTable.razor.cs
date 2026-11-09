using Microsoft.AspNetCore.Components;

namespace MyApp.Components.UI;

public partial class DataTable<TItem>
{
    /// <summary>Columnas de la tabla.</summary>
    [Parameter]
    public IReadOnlyList<DataTableColumn> Columns { get; set; } = [];

    /// <summary>Filas a mostrar.</summary>
    [Parameter]
    public IReadOnlyList<TItem> Items { get; set; } = [];

    /// <summary>Celdas de una fila. Debe devolver un <c>td</c> por columna.</summary>
    [Parameter]
    public RenderFragment<TItem>? RowTemplate { get; set; }

    /// <summary>Descripcion de la tabla. Solo la leen los lectores de pantalla.</summary>
    [Parameter]
    public string? Caption { get; set; }

    /// <summary>Texto cuando no hay filas.</summary>
    [Parameter]
    public string EmptyText { get; set; } = "Sin registros";

    /// <summary>Activa la paginacion en el pie de la tabla.</summary>
    [Parameter]
    public bool Paginated { get; set; }

    /// <summary>Pagina actual (base 1).</summary>
    [Parameter]
    public int CurrentPage { get; set; } = 1;

    /// <summary>Tamano de pagina.</summary>
    [Parameter]
    public int PageSize { get; set; } = 10;

    /// <summary>Total de registros (para calcular paginas).</summary>
    [Parameter]
    public int TotalCount { get; set; }

    /// <summary>Se dispara al cambiar de pagina.</summary>
    [Parameter]
    public EventCallback<int> OnPageChanged { get; set; }

    private int TotalPages => PageSize <= 0
        ? 1
        : Math.Max(1, (int)Math.Ceiling((double)TotalCount / PageSize));

    private async Task ChangePage(int page)
    {
        if (page < 1 || page > TotalPages || page == CurrentPage)
        {
            return;
        }

        await OnPageChanged.InvokeAsync(page);
    }
}
