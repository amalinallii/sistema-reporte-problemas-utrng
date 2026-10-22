using Api.Common.Errors;
using Api.DTOs;
using Api.Mappings;
using Api.Storage;
using Api.Storage.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/media")]
public class MediaController : ControllerBase
{
    private readonly IMediaStorage storage;
    private readonly MediaMapper mapper;

    public MediaController(IMediaStorage storage, MediaMapper mapper)
    {
        this.storage = storage;
        this.mapper = mapper;
    }

    /// <summary>Guarda una imagen en la categoría indicada.</summary>
    [HttpPost("{category}")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<MediaFileDto>> Save(
        MediaCategory category,
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file is null || file.Length == 0)
        {
            throw ApiException.BadRequest("No se recibió ningún archivo.");
        }

        await using var content = file.OpenReadStream();

        var stored = await storage.SaveAsync(
            category,
            content,
            file.FileName,
            file.Length,
            cancellationToken);

        var dto = mapper.ToDto(stored);

        return Created(dto.Url, dto);
    }

    /// <summary>Elimina un archivo de medios por su ruta relativa.</summary>
    [HttpDelete]
    public async Task<IActionResult> Delete([FromQuery] string path, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw ApiException.BadRequest("Debes indicar la ruta del archivo.");
        }

        var removed = await storage.DeleteAsync(path, cancellationToken);

        return removed ? NoContent() : NotFound();
    }
}
