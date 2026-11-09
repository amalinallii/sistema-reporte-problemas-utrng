using Api.Common.Errors;
using Api.Common.Pagination;
using Api.Data;
using Api.DTOs;
using Api.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/specialties")]
public class SpecialtiesController : ControllerBase
{
    private readonly ISpecialtyService specialtyService;

    public SpecialtiesController(ISpecialtyService specialtyService)
    {
        this.specialtyService = specialtyService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SpecialtyDto>>> GetAll(CancellationToken cancellationToken)
    {
        var specialties = await specialtyService.GetAllAsync(cancellationToken);
        return Ok(specialties);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<PagedResult<SpecialtyDto>>> GetPaged(
        [FromQuery] PaginationRequest request,
        CancellationToken cancellationToken)
    {
        var paged = await specialtyService.GetPagedAsync(request, cancellationToken);
        return Ok(paged);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SpecialtyDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var specialty = await specialtyService.GetByIdAsync(id, cancellationToken);
        if (specialty is null)
        {
            throw ApiException.NotFound();
        }

        return Ok(specialty);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<SpecialtyDto>> Create(CreateSpecialtyRequest request, CancellationToken cancellationToken)
    {
        var created = await specialtyService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<SpecialtyDto>> Update(Guid id, UpdateSpecialtyRequest request, CancellationToken cancellationToken)
    {
        var updated = await specialtyService.UpdateAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await specialtyService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}