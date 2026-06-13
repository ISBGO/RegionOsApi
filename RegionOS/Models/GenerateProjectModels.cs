namespace RegionOS.Models;

public class GenerateProjectRequest
{
    public string RegionId { get; set; } = string.Empty;
    public string OpportunityId { get; set; } = string.Empty;
    public string PlanId { get; set; } = string.Empty;
}

public class ProjectGenerationResponse
{
    public string ProjectName { get; set; } = string.Empty;
    public string ExecutiveSummary { get; set; } = string.Empty;
    public decimal EstimatedInvestment { get; set; }
    public int ImplementationMonths { get; set; }
    public List<ProjectPhase> Phases { get; set; } = [];
    public List<string> RequiredEquipment { get; set; } = [];
    public List<string> Risks { get; set; } = [];
    public List<string> Recommendations { get; set; } = [];
}

public class ProjectPhase
{
    public string Name { get; set; } = string.Empty;
    public int DurationMonths { get; set; }
}
