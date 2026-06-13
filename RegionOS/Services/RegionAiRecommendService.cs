using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;
using RegionOS.Models;
using RegionOS.Services.Ai;

namespace RegionOS.Services;

public interface IRegionAiRecommendService
{
    Task<AiRecommendationResponse> RecommendAsync(string regionId, CancellationToken ct = default);
}

public class RegionAiRecommendService : IRegionAiRecommendService
{
    private readonly IRegionDataService _data;
    private readonly IAiProviderFactory _aiFactory;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    public RegionAiRecommendService(IRegionDataService data, IAiProviderFactory aiFactory)
    {
        _data = data;
        _aiFactory = aiFactory;
    }

    public async Task<AiRecommendationResponse> RecommendAsync(string regionId, CancellationToken ct = default)
    {
        var region = _data.FindRegionById(regionId)
            ?? throw new KeyNotFoundException($"Región '{regionId}' no encontrada.");

        var provider = _aiFactory.GetProvider();
        var rawJson = await provider.CompleteAsync(BuildSystemPrompt(), BuildUserPrompt(region), ct);
        var ranking = ParseRawRanking(rawJson);

        return MergeWithFullData(region, ranking);
    }

    private static string BuildSystemPrompt() =>
        """
        Eres un analista experto en mercados locales, desarrollo económico regional y viabilidad de negocios.
        Tu tarea es evaluar qué oportunidades de negocio encajan mejor con el contexto específico de una región.
        Instrucciones:
        - Analiza indicadores, escaseces, recursos y saturación de mercado.
        - Prioriza oportunidades que resuelven escaseces severas o aprovechan recursos únicos disponibles.
        - Penaliza oportunidades en sectores ya saturados sin ventaja diferencial.
        - Responde ÚNICAMENTE con un objeto JSON válido, sin markdown ni texto extra.
        """;

    private static string BuildUserPrompt(RegionAnalysis region)
    {
        var sb = new StringBuilder();

        sb.AppendLine("Evalúa y rankea estas oportunidades de negocio para la siguiente región:\n");

        sb.AppendLine("## CONTEXTO DE LA REGIÓN");
        sb.AppendLine($"- Nombre: {region.Region.Nombre}, {region.Region.Estado}");
        sb.AppendLine($"- Tipo: {region.Region.Tipo}");
        sb.AppendLine($"- Población: {region.Region.Poblacion:N0} | PIB per cápita: ${region.Indicadores.PibPerCapitaUsd:N0} USD");
        sb.AppendLine($"- Tasa de desempleo: {region.Indicadores.TasaDesempleo}%");
        sb.AppendLine($"- IDH: {region.Indicadores.IndiceDesarrolloHumano} | Coef. Gini: {region.Indicadores.Gini}");
        sb.AppendLine($"- Población joven (18-35): {region.Indicadores.PorcentajePoblacionJoven}%");
        sb.AppendLine($"- Crecimiento poblacional: {region.Indicadores.TasaCrecimientoPoblacional}%/año");

        sb.AppendLine("\n## SECTORES DOMINANTES (ya saturados o establecidos)");
        foreach (var n in region.Negocios.OrderByDescending(n => n.PorcentajeDelTotal))
            sb.AppendLine($"- {n.Sector}: {n.PorcentajeDelTotal}% del mercado ({n.CantidadEstimada:N0} negocios, predominancia {n.Predominancia})");

        sb.AppendLine("\n## ESCASECES DETECTADAS (señales de mercado sin cubrir)");
        foreach (var e in region.Escaseces)
            sb.AppendLine($"- [Severidad {e.Severidad}] {e.Area}: {e.Descripcion}");

        sb.AppendLine("\n## RECURSOS DISPONIBLES EN LA REGIÓN");
        foreach (var r in region.Recursos)
            sb.AppendLine($"- {r.Nombre} (disponibilidad: {r.Disponibilidad}): {r.Descripcion}");

        sb.AppendLine("\n## OPORTUNIDADES A EVALUAR");
        for (int i = 0; i < region.Oportunidades.Count; i++)
        {
            var o = region.Oportunidades[i];
            sb.AppendLine($"\n{i + 1}. ID: \"{o.Id}\"");
            sb.AppendLine($"   Título: {o.Titulo}");
            sb.AppendLine($"   Sector: {o.Sector}");
            sb.AppendLine($"   Confianza base del dataset: {o.Confianza}%");
            sb.AppendLine($"   Descripción: {o.Descripcion}");
            sb.AppendLine($"   Impacto potencial: {o.ImpactoPotencial} | Viabilidad base: {o.Viabilidad}");
        }

        sb.AppendLine("""

## ESQUEMA DE RESPUESTA (JSON exacto, sin texto adicional):
{
  "resumenRegion": "2-3 oraciones describiendo el contexto clave y qué perfil de negocio tiene más sentido aquí dado los datos",
  "oportunidadesRankeadas": [
    {
      "id": "id-exacto-de-la-oportunidad",
      "posicion": 1,
      "confianzaAjustada": 88,
      "razonamiento": "1-2 oraciones específicas explicando por qué encaja con el contexto de esta región en particular"
    }
  ],
  "alertas": [
    "Factor de riesgo o condición contextual relevante para esta región específica"
  ]
}
Incluye TODAS las oportunidades en oportunidadesRankeadas, rankeadas de mejor (1) a peor.
""");

        return sb.ToString();
    }

    private static AiRankingRaw ParseRawRanking(string raw)
    {
        var clean = Regex.Replace(raw.Trim(), @"^```(?:json)?\s*|\s*```$", string.Empty, RegexOptions.Multiline).Trim();
        return JsonSerializer.Deserialize<AiRankingRaw>(clean, JsonOptions)
            ?? throw new InvalidOperationException("El proveedor de IA devolvió una respuesta no parseable.");
    }

    private static AiRecommendationResponse MergeWithFullData(RegionAnalysis region, AiRankingRaw ranking)
    {
        var opportunityMap = region.Oportunidades.ToDictionary(o => o.Id, StringComparer.OrdinalIgnoreCase);

        var ranked = ranking.OportunidadesRankeadas
            .OrderBy(r => r.Posicion)
            .Select(r =>
            {
                opportunityMap.TryGetValue(r.Id, out var original);
                return new RankedOpportunity
                {
                    Posicion          = r.Posicion,
                    ConfianzaAjustada = r.ConfianzaAjustada,
                    Razonamiento      = r.Razonamiento,
                    Id                = original?.Id ?? r.Id,
                    Titulo            = original?.Titulo ?? r.Id,
                    Sector            = original?.Sector ?? string.Empty,
                    Descripcion       = original?.Descripcion ?? string.Empty,
                    ImpactoPotencial  = original?.ImpactoPotencial ?? string.Empty,
                    Viabilidad        = original?.Viabilidad ?? string.Empty,
                    HorizonteTemporal = original?.HorizonteTemporal ?? string.Empty,
                    Planes            = original?.Planes ?? []
                };
            })
            .ToList();

        // Append any opportunities the AI omitted (safety net)
        var rankedIds = ranked.Select(r => r.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        foreach (var o in region.Oportunidades.Where(o => !rankedIds.Contains(o.Id)))
        {
            ranked.Add(new RankedOpportunity
            {
                Posicion          = ranked.Count + 1,
                ConfianzaAjustada = o.Confianza,
                Razonamiento      = "Sin evaluación específica.",
                Id                = o.Id,
                Titulo            = o.Titulo,
                Sector            = o.Sector,
                Descripcion       = o.Descripcion,
                ImpactoPotencial  = o.ImpactoPotencial,
                Viabilidad        = o.Viabilidad,
                HorizonteTemporal = o.HorizonteTemporal,
                Planes            = o.Planes
            });
        }

        return new AiRecommendationResponse
        {
            ResumenRegion          = ranking.ResumenRegion,
            OportunidadesRankeadas = ranked,
            Alertas                = ranking.Alertas
        };
    }
}
