using System.Text.Json;
using System.Text.Json.Serialization;
using RegionOS.Models;

namespace RegionOS.Services;

public interface IRegionDataService
{
    RegionAnalysis? FindRegion(string pais, string ciudad, string codigoPostal);
    RegionAnalysis? FindRegionById(string regionId);
    Oportunidad? FindOpportunityById(string opportunityId);
    IReadOnlyList<string> GetAvailableRegions();
}

public class RegionDataService : IRegionDataService
{
    private readonly List<RegionRecord> _records;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    public RegionDataService(IWebHostEnvironment env)
    {
        var path = Path.Combine(env.ContentRootPath, "Data", "regions.json");
        var json = File.ReadAllText(path);
        var dataset = JsonSerializer.Deserialize<RegionDataset>(json, JsonOptions)
            ?? throw new InvalidOperationException("No se pudo cargar el dataset de regiones.");
        _records = dataset.Regions;
    }

    public RegionAnalysis? FindRegion(string pais, string ciudad, string codigoPostal)
    {
        var normalize = (string s) => s.Trim().ToLowerInvariant()
            .Replace("á", "a").Replace("é", "e").Replace("í", "i")
            .Replace("ó", "o").Replace("ú", "u").Replace("ü", "u");

        var nPais = normalize(pais);
        var nCiudad = normalize(ciudad);
        var nCp = normalize(codigoPostal);

        var record = _records.FirstOrDefault(r =>
            normalize(r.Pais) == nPais &&
            normalize(r.Ciudad) == nCiudad &&
            normalize(r.CodigoPostal) == nCp);

        record ??= _records.FirstOrDefault(r =>
            normalize(r.Pais) == nPais &&
            normalize(r.Ciudad) == nCiudad);

        if (record == null && nCp.Length >= 3)
        {
            var prefix = nCp[..3];
            record = _records.FirstOrDefault(r =>
                normalize(r.Pais) == nPais &&
                normalize(r.CodigoPostal).StartsWith(prefix));
        }

        if (record == null) return null;

        return new RegionAnalysis
        {
            RegionId = record.Id,
            Region = record.Region,
            Indicadores = record.Indicadores,
            Recursos = record.Recursos,
            Negocios = record.Negocios,
            Escaseces = record.Escaseces,
            Oportunidades = record.Oportunidades
        };
    }

    public RegionAnalysis? FindRegionById(string regionId)
    {
        var record = _records.FirstOrDefault(r =>
            r.Id.Equals(regionId, StringComparison.OrdinalIgnoreCase));

        if (record == null) return null;

        return new RegionAnalysis
        {
            RegionId = record.Id,
            Region = record.Region,
            Indicadores = record.Indicadores,
            Recursos = record.Recursos,
            Negocios = record.Negocios,
            Escaseces = record.Escaseces,
            Oportunidades = record.Oportunidades
        };
    }

    public Oportunidad? FindOpportunityById(string opportunityId)
    {
        var nId = opportunityId.Trim().ToLowerInvariant();
        return _records
            .SelectMany(r => r.Oportunidades)
            .FirstOrDefault(o => o.Id.ToLowerInvariant() == nId);
    }

    public IReadOnlyList<string> GetAvailableRegions() =>
        _records.Select(r => $"{r.Ciudad}, {r.Estado} ({r.CodigoPostal})").ToList();
}
