using Microsoft.AspNetCore.Mvc;
using RegionOS.Models;
using RegionOS.Services;

namespace RegionOS.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class RegionController : ControllerBase
{
    private readonly IRegionDataService _service;
    private readonly IRegionAiRecommendService _recommend;

    public RegionController(IRegionDataService service, IRegionAiRecommendService recommend)
    {
        _service = service;
        _recommend = recommend;
    }

    /// <summary>
    /// Analiza una región geográfica y devuelve indicadores, recursos, negocios, escaseces y oportunidades.
    /// </summary>
    [HttpPost("analyze")]
    [ProducesResponseType(typeof(RegionAnalysis), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public ActionResult<RegionAnalysis> Analyze([FromBody] RegionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Ciudad) && string.IsNullOrWhiteSpace(request.CodigoPostal))
            return BadRequest(new { error = "Se requiere al menos 'ciudad' o 'codigoPostal'." });

        var result = _service.FindRegion(request.Pais, request.Ciudad, request.CodigoPostal);

        if (result is null)
        {
            var available = _service.GetAvailableRegions();
            return NotFound(new
            {
                error = $"No se encontró información para '{request.Ciudad}' ({request.CodigoPostal}), {request.Pais}.",
                regionesDisponibles = available
            });
        }

        return Ok(result);
    }

    /// <summary>
    /// Usa IA para analizar el contexto de la región y rankear las oportunidades según su viabilidad real.
    /// </summary>
    [HttpPost("ai-recommend")]
    [ProducesResponseType(typeof(AiRecommendationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AiRecommendationResponse>> AiRecommend(
        [FromBody] AiRecommendRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.RegionId))
            return BadRequest(new { error = "El campo 'regionId' es requerido." });

        try
        {
            var result = await _recommend.RecommendAsync(request.RegionId, ct);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    /// <summary>
    /// Lista todas las regiones disponibles en el dataset.
    /// </summary>
    [HttpGet("available")]
    [ProducesResponseType(typeof(IEnumerable<string>), StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<string>> Available() =>
        Ok(_service.GetAvailableRegions());
}
