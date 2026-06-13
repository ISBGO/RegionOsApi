namespace RegionOS.Models;

public class RegionAnalysis
{
    public string RegionId { get; set; } = string.Empty;
    public RegionInfo Region { get; set; } = new();
    public Indicadores Indicadores { get; set; } = new();
    public List<Recurso> Recursos { get; set; } = [];
    public List<Negocio> Negocios { get; set; } = [];
    public List<Escasez> Escaseces { get; set; } = [];
    public List<Oportunidad> Oportunidades { get; set; } = [];
}

public class RegionInfo
{
    public string Nombre { get; set; } = string.Empty;
    public string Pais { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Ciudad { get; set; } = string.Empty;
    public string CodigoPostal { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public int Poblacion { get; set; }
    public double SuperficieKm2 { get; set; }
    public double DensidadPoblacional { get; set; }
    public Coordenadas Coordenadas { get; set; } = new();
}

public class Coordenadas
{
    public double Lat { get; set; }
    public double Lng { get; set; }
}

public class Indicadores
{
    public double PibPerCapitaUsd { get; set; }
    public double TasaDesempleo { get; set; }
    public double IndiceDesarrolloHumano { get; set; }
    public double Gini { get; set; }
    public double TasaAlfabetizacion { get; set; }
    public double CoberturaServiciosSalud { get; set; }
    public double AccesoAguaPotable { get; set; }
    public int CalidadAireAqi { get; set; }
    public double PorcentajePoblacionJoven { get; set; }
    public double TasaCrecimientoPoblacional { get; set; }
}

public class Recurso
{
    public string Nombre { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Disponibilidad { get; set; } = string.Empty;
}

public class Negocio
{
    public string Sector { get; set; } = string.Empty;
    public int CantidadEstimada { get; set; }
    public string Predominancia { get; set; } = string.Empty;
    public double PorcentajeDelTotal { get; set; }
}

public class Escasez
{
    public string Area { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Severidad { get; set; } = string.Empty;
    public string PoblacionAfectada { get; set; } = string.Empty;
}

public class Oportunidad
{
    public string Id { get; set; } = string.Empty;
    public string Titulo { get; set; } = string.Empty;
    public string Sector { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string ImpactoPotencial { get; set; } = string.Empty;
    public string Viabilidad { get; set; } = string.Empty;
    public string HorizonteTemporal { get; set; } = string.Empty;
    public int Confianza { get; set; }
    public List<OpportunityPlan> Planes { get; set; } = [];
}

public class OpportunityPlan
{
    public string Id { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public decimal PresupuestoMinimo { get; set; }
    public decimal PresupuestoMaximo { get; set; }
    public int EmpleosGenerados { get; set; }
    public int TiempoImplementacionMeses { get; set; }
    public List<string> Equipamiento { get; set; } = [];
}
