
using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using ProjetCitoyens.Models;

namespace ProjetCitoyens.Services;

public interface IGeocodingService
{
    Task<List<GeoResultat>> RechercherAsync(
        string adresse,
        CancellationToken ct = default);
}

public class NominatimGeocodingService : IGeocodingService
{
    private readonly HttpClient _http;

    public NominatimGeocodingService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<GeoResultat>> RechercherAsync(
        string adresse,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(adresse))
            return new();

        var url = "search?format=jsonv2&limit=5&countrycodes=ca&accept-language=fr"
                + "&viewbox=-72.9,46.5,-72.3,46.2&bounded=0"
                + $"&q={Uri.EscapeDataString(adresse.Trim())}";

        var brut = await _http.GetFromJsonAsync<List<NominatimDto>>(url, ct)
                   ?? new();

        return brut.Select(r => new GeoResultat(
            r.DisplayName,
            double.Parse(r.Lat, CultureInfo.InvariantCulture),
            double.Parse(r.Lon, CultureInfo.InvariantCulture)
        )).ToList();
    }
}

internal record NominatimDto(
    [property: JsonPropertyName("display_name")] string DisplayName,
    string Lat,
    string Lon
);
