using Api.Common.Errors;
using Api.Common.Pagination;
using Api.DTOs;
using Api.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/locations")]
public class LocationsController : ControllerBase
{
    private readonly ILocationService locationService;

    public LocationsController(ILocationService locationService)
    {
        this.locationService = locationService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<LocationDto>>> GetAll(CancellationToken cancellationToken)
    {
        var locations = await locationService.GetAllAsync(cancellationToken);

        return Ok(locations);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<LocationDto>>> GetPaged(
        [FromQuery] PaginationRequest request,
        CancellationToken cancellationToken)
    {
        var paged = await locationService.GetPagedAsync(request, cancellationToken);

        return Ok(paged);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<LocationDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var location = await locationService.GetByIdAsync(id, cancellationToken);

        if (location is null)
        {
            throw ApiException.NotFound();
        }

        return Ok(location);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await locationService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }

    [HttpPost]
    public async Task<ActionResult<LocationDto>> Create(CreateLocationRequest request, CancellationToken cancellationToken)
    {
        var created = await locationService.CreateAsync(request, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}
