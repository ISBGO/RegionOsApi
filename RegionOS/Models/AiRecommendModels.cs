namespace RegionOS.Models;

public class AiRecommendRequest
{
    public string RegionId { get; set; } = string.Empty;
}

public class AiRecommendationResponse
{
    public string ResumenRegion { get; set; } = string.Empty;
    public List<RankedOpportunity> OportunidadesRankeadas { get; set; } = [];
    public List<string> Alertas { get; set; } = [];
}

public class RankedOpportunity
{
    // AI ranking
    public int Posicion { get; set; }
    public int ConfianzaAjustada { get; set; }
    public string Razonamiento { get; set; } = string.Empty;
    // Original opportunity data (merged)
    public string Id { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string ImpactoPotencial { get; set; } = string.Empty;
    public string Viabilidad { get; set; } = string.Empty;
    public string HorizonteTemporal { get; set; } = string.Empty;
    public List<OpportunityPlan> Planes { get; set; } = [];
}

// Internal AI response shape (before merging with full data)
internal class AiRankingRaw
{
    public string ResumenRegion { get; set; } = string.Empty;
    public List<AiRankItem> OportunidadesRankeadas { get; set; } = [];
    public List<string> Alertas { get; set; } = [];
}

internal class AiRankItem
{
    public string Id { get; set; } = string.Empty;
    public int Posicion { get; set; }
    public int ConfianzaAjustada { get; set; }
    public string Razonamiento { get; set; } = string.Empty;
}
