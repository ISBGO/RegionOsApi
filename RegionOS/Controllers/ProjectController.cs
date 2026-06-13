using Microsoft.AspNetCore.Mvc;
using RegionOS.Models;
using RegionOS.Services;

namespace RegionOS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ProjectController : ControllerBase
{
    private readonly IRegionDataService _data;
    private readonly IProjectGenerationService _generator;

    public ProjectController(IRegionDataService data, IProjectGenerationService generator)
    {
        _data = data;
        _generator = generator;
    }

    /// <summary>
    /// Obtiene los planes de implementación disponibles para una oportunidad seleccionada.
    /// </summary>
    [HttpPost("options")]
    [ProducesResponseType(typeof(ProjectOptionsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<ProjectOptionsResponse> GetOptions([FromBody] ProjectOptionsRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.OpportunityId))
            return BadRequest(new { error = "El campo 'opportunityId' es requerido." });

        var opportunity = _data.FindOpportunityById(request.OpportunityId);

        if (opportunity is null)
            return NotFound(new { error = $"No se encontró la oportunidad '{request.OpportunityId}'." });

        return Ok(new ProjectOptionsResponse
        {
            OpportunityId = opportunity.Id,
            OpportunityName = opportunity.Titulo,
            Sector = opportunity.Sector,
            Descripcion = opportunity.Descripcion,
            Confianza = opportunity.Confianza,
            Planes = opportunity.Planes
        });
    }

    /// <summary>
    /// Genera un proyecto ejecutable completo usando IA a partir de una región, oportunidad y plan seleccionados.
    /// </summary>
    [HttpPost("generate")]
    [ProducesResponseType(typeof(ProjectGenerationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ProjectGenerationResponse>> Generate(
        [FromBody] GenerateProjectRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.RegionId) ||
            string.IsNullOrWhiteSpace(request.OpportunityId) ||
            string.IsNullOrWhiteSpace(request.PlanId))
        {
            return BadRequest(new { error = "Los campos 'regionId', 'opportunityId' y 'planId' son requeridos." });
        }

        try
        {
            var result = await _generator.GenerateAsync(request.RegionId, request.OpportunityId, request.PlanId, ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }
}
