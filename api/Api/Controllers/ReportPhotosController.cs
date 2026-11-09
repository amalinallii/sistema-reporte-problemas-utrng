using Api.Common.Errors;
using Api.DTOs;
using Api.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/report-photos")]
public class ReportPhotosController : ControllerBase
{
    private readonly IReportPhotoService reportPhotoService;

    public ReportPhotosController(IReportPhotoService reportPhotoService)
    {
        this.reportPhotoService = reportPhotoService;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ReportPhotoDto>>> GetAll(
        [FromQuery] Guid? reportId,
        CancellationToken cancellationToken)
    {
        if (reportId.HasValue)
        {
            var byReport = await reportPhotoService.GetByReportIdAsync(reportId.Value, cancellationToken);
            return Ok(byReport);
        }

        var all = await reportPhotoService.GetAllAsync(cancellationToken);
        return Ok(all);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ReportPhotoDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var photo = await reportPhotoService.GetByIdAsync(id, cancellationToken);
        if (photo is null)
        {
            throw ApiException.NotFound();
        }

        return Ok(photo);
    }

    [HttpPost]
    public async Task<ActionResult<ReportPhotoDto>> Create(CreateReportPhotoRequest request, CancellationToken cancellationToken)
    {
        var created = await reportPhotoService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ReportPhotoDto>> Update(Guid id, UpdateReportPhotoRequest request, CancellationToken cancellationToken)
    {
        var updated = await reportPhotoService.UpdateAsync(id, request, cancellationToken);
        return Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await reportPhotoService.DeleteAsync(id, cancellationToken);
        return NoContent();
    }
}