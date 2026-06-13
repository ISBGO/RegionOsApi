namespace RegionOS.Models;

public class ProjectOptionsRequest
{
    public string RegionId { get; set; } = string.Empty;
    public string OpportunityId { get; set; } = string.Empty;
}

public class ProjectOptionsResponse
{
    public string OpportunityId { get; set; } = string.Empty;
    public string OpportunityName { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public int Confianza { get; set; }
    public List<OpportunityPlan> Planes { get; set; } = [];
}
