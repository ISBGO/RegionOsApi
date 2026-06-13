using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using RegionOS.Models;
using RegionOS.Services.Ai;

namespace RegionOS.Services;

public interface IProjectGenerationService
{
    Task<ProjectGenerationResponse> GenerateAsync(
        string regionId, string opportunityId, string planId, CancellationToken ct = default);
}

public class ProjectGenerationService : IProjectGenerationService
{
    private readonly IRegionDataService _data;
    private readonly IAiProviderFactory _aiFactory;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    public ProjectGenerationService(IRegionDataService data, IAiProviderFactory aiFactory)
    {
        _data = data;
        _aiFactory = aiFactory;
    }

    public async Task<ProjectGenerationResponse> GenerateAsync(
        string regionId, string opportunityId, string planId, CancellationToken ct = default)
    {
        var region = _data.FindRegionById(regionId)
            ?? throw new KeyNotFoundException($"Región '{regionId}' no encontrada.");

        var opportunity = region.Oportunidades.FirstOrDefault(o =>
            o.Id.Equals(opportunityId, StringComparison.OrdinalIgnoreCase))
            ?? throw new KeyNotFoundException($"Oportunidad '{opportunityId}' no encontrada en la región.");

        var plan = opportunity.Planes.FirstOrDefault(p =>
            p.Id.Equals(planId, StringComparison.OrdinalIgnoreCase))
            ?? throw new KeyNotFoundException($"Plan '{planId}' no encontrado en la oportunidad.");

        var provider = _aiFactory.GetProvider();
        var systemPrompt = BuildSystemPrompt();
        var userPrompt = BuildUserPrompt(region, opportunity, plan);

        var rawJson = await provider.CompleteAsync(systemPrompt, userPrompt, ct);
        return ParseResponse(rawJson);
    }

    private static string BuildSystemPrompt() =>
        """
        Eres un consultor experto en desarrollo regional, sostenibilidad y creación de negocios en México y Latinoamérica.
        Tu tarea es generar proyectos ejecutables, realistas y viables basados en el análisis territorial proporcionado.
        Instrucciones estrictas:
        - Responde ÚNICAMENTE con un objeto JSON válido, sin texto adicional, sin bloques de código markdown.
        - No inventes presupuestos fuera del rango indicado.
        - Prioriza sostenibilidad, viabilidad y generación de empleo local.
        - Las fases deben sumar exactamente el total de meses de implementación.
        - Los riesgos y recomendaciones deben ser específicos para el contexto regional.
        """;

    private static string BuildUserPrompt(
        RegionAnalysis region, Oportunidad opportunity, OpportunityPlan plan)
    {
        var sb = new StringBuilder();

        sb.AppendLine("Genera un proyecto ejecutable con base en la siguiente información territorial:\n");

        sb.AppendLine("## DATOS DE LA REGIÓN");
        sb.AppendLine($"- Nombre: {region.Region.Nombre}, {region.Region.Estado}");
        sb.AppendLine($"- Tipo: {region.Region.Tipo}");
        sb.AppendLine($"- Población: {region.Region.Poblacion:N0} habitantes");
        sb.AppendLine($"- PIB per cápita: ${region.Indicadores.PibPerCapitaUsd:N0} USD");
        sb.AppendLine($"- Tasa de desempleo: {region.Indicadores.TasaDesempleo}%");
        sb.AppendLine($"- IDH: {region.Indicadores.IndiceDesarrolloHumano}");
        sb.AppendLine($"- Población joven (18-35): {region.Indicadores.PorcentajePoblacionJoven}%");
        sb.AppendLine($"- Crecimiento poblacional: {region.Indicadores.TasaCrecimientoPoblacional}% anual");

        if (region.Escaseces.Count > 0)
        {
            sb.AppendLine("\n## PRINCIPALES ESCASECES DETECTADAS");
            foreach (var e in region.Escaseces)
                sb.AppendLine($"- {e.Area} ({e.Severidad}): {e.Descripcion}");
        }

        if (region.Recursos.Count > 0)
        {
            sb.AppendLine("\n## RECURSOS DISPONIBLES");
            foreach (var r in region.Recursos)
                sb.AppendLine($"- {r.Nombre} ({r.Tipo}, disponibilidad {r.Disponibilidad}): {r.Descripcion}");
        }

        sb.AppendLine("\n## OPORTUNIDAD SELECCIONADA");
        sb.AppendLine($"- Nombre: {opportunity.Titulo}");
        sb.AppendLine($"- Sector: {opportunity.Sector}");
        sb.AppendLine($"- Descripción: {opportunity.Descripcion}");
        sb.AppendLine($"- Impacto potencial: {opportunity.ImpactoPotencial}");
        sb.AppendLine($"- Viabilidad: {opportunity.Viabilidad}");
        sb.AppendLine($"- Horizonte temporal: {opportunity.HorizonteTemporal}");
        sb.AppendLine($"- Índice de confianza del análisis: {opportunity.Confianza}%");

        sb.AppendLine("\n## PLAN DE INVERSIÓN SELECCIONADO");
        sb.AppendLine($"- Nombre del plan: {plan.Nombre}");
        sb.AppendLine($"- Presupuesto: ${plan.PresupuestoMinimo:N0} – ${plan.PresupuestoMaximo:N0} MXN");
        sb.AppendLine($"- Empleos directos a generar: {plan.EmpleosGenerados}");
        sb.AppendLine($"- Tiempo de implementación estimado: {plan.TiempoImplementacionMeses} meses");
        sb.AppendLine($"- Equipamiento sugerido: {string.Join(", ", plan.Equipamiento)}");

        sb.AppendLine("""

## ESQUEMA DE RESPUESTA REQUERIDO
Devuelve EXACTAMENTE este JSON, completando todos los campos:
{
  "projectName": "Nombre comercial del proyecto",
  "executiveSummary": "Resumen ejecutivo de 3-4 oraciones explicando el proyecto, su justificación y su impacto esperado.",
  "estimatedInvestment": 0,
  "implementationMonths": 0,
  "phases": [
    { "name": "Nombre de la fase", "durationMonths": 0 }
  ],
  "requiredEquipment": ["equipo 1", "equipo 2"],
  "risks": ["riesgo 1", "riesgo 2", "riesgo 3"],
  "recommendations": ["recomendación 1", "recomendación 2", "recomendación 3"]
}
""");

        return sb.ToString();
    }

    private static ProjectGenerationResponse ParseResponse(string raw)
    {
        // Strip markdown code blocks if the model wraps the JSON
        var clean = Regex.Replace(raw.Trim(), @"^```(?:json)?\s*|\s*```$", string.Empty, RegexOptions.Multiline).Trim();

        return JsonSerializer.Deserialize<ProjectGenerationResponse>(clean, JsonOptions)
            ?? throw new InvalidOperationException("El proveedor de IA devolvió una respuesta que no se pudo deserializar.");
    }
}
