namespace RegionOS.Models;

public class RegionDataset
{
    public List<RegionRecord> Regions { get; set; } = [];
}

public class RegionRecord
{
    public string Id { get; set; } = string.Empty;
    public string Pais { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public RegionInfo Region { get; set; } = new();
    public Indicadores Indicadores { get; set; } = new();
    public List<Recurso> Recursos { get; set; } = [];
    public List<Negocio> Negocios { get; set; } = [];
    public List<Escasez> Escaseces { get; set; } = [];
    public List<Oportunidad> Oportunidades { get; set; } = [];
}
