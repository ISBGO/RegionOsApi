using Microsoft.AspNetCore.Mvc;
using RegionOS.Models;
using RegionOS.Services;

namespace RegionOS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class OpportunityController : ControllerBase
{
    private readonly IRegionDataService _service;

    public OpportunityController(IRegionDataService service) => _service = service;

    /// <summary>
    /// Obtiene el detalle completo de una oportunidad incluyendo todos sus planes de implementación.
    /// </summary>
    [HttpGet("{opportunityId}")]
    [ProducesResponseType(typeof(Oportunidad), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    public ActionResult<Oportunidad> GetById(string opportunityId)
    {
        var opportunity = _service.FindOpportunityById(opportunityId);

        if (opportunity is null)
            return NotFound(new { error = $"No se encontró la oportunidad con id '{opportunityId}'." });

        return Ok(opportunity);
    }
}
