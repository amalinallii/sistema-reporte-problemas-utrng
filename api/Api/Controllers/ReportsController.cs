using System.Security.Claims;
using Api.Common.Errors;
using Api.Data;
using Api.DTOs;
using Api.Services.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService reportService;

    public ReportsController(IReportService reportService)
    {
        this.reportService = reportService;
    }

    [HttpPost]
    [Authorize(Roles = Roles.User)]
    public async Task<ActionResult<ReportDto>> Create(
        CreateReportRequest request,
        CancellationToken cancellationToken)
    {
        ReportDto created = await reportService.CreateAsync(CurrentUserId, request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ReportDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        ReportDto? report = await reportService.GetByIdAsync(
            id,
            CurrentUserId,
            CanViewAllReports,
            cancellationToken);

        if (report is null)
        {
            throw ApiException.NotFound();
        }

        return Ok(report);
    }

    [HttpGet]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<IReadOnlyList<ReportDto>>> GetAll(CancellationToken cancellationToken)
    {
        IReadOnlyList<ReportDto> reports = await reportService.GetAllAsync(
            CurrentUserId,
            CanViewAllReports,
            cancellationToken);

        return Ok(reports);
    }

    private Guid CurrentUserId
        => Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out Guid id)
            ? id
            : throw ApiException.Unauthorized();

    private bool CanViewAllReports
        => User.IsInRole(Roles.Admin);
}
