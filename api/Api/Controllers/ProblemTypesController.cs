using Api.DTOs;
using Api.Services.Contracts;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/problem-types")]
public class ProblemTypesController : ControllerBase
{
    private readonly IProblemTypeService problemTypeService;

    public ProblemTypesController(IProblemTypeService problemTypeService)
    {
        this.problemTypeService = problemTypeService;
    }

    /// <summary>Catalogo de tipos de problema activos, ordenado por especialidad.</summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProblemTypeDto>>> GetAll(CancellationToken cancellationToken)
    {
        var problemTypes = await problemTypeService.GetAllAsync(cancellationToken);

        return Ok(problemTypes);
    }
}
