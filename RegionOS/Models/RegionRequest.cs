namespace RegionOS.Models;

public class RegionRequest
{
    public string Pais { get; set; } = "Mexico";
    public string Ciudad { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public double RadioKm { get; set; } = 10;
}
