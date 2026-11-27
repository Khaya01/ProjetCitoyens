using System.Globalization;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace ProjetCitoyens.Services;

public record GeoResultat(string NomAffiche, double Latitude, double Longitude);

public interface IGeocodingService
{
    Task<List<GeoResultat>> RechercherAsync(string adresse, CancellationToken ct = default);
}

// Calls the free Nominatim API (OpenStreetMap). Returns up to 5 matches so the admin
// can pick the right one. The search is biased toward the Trois-Rivières area.
public class NominatimGeocodingService : IGeocodingService
{
    private readonly HttpClient _http;
    public NominatimGeocodingService(HttpClient http) => _http = http;

    public async Task<List<GeoResultat>> RechercherAsync(string adresse, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(adresse)) return new();

        // viewbox = left,top,right,bottom around Trois-Rivières; bounded=0 means "prefer", not "only".
        var url = "search?format=jsonv2&limit=5&countrycodes=ca&accept-language=fr"
                + "&viewbox=-72.9,46.5,-72.3,46.2&bounded=0"
                + $"&q={Uri.EscapeDataString(adresse.Trim())}";

        var brut = await _http.GetFromJsonAsync<List<NominatimDto>>(url, ct) ?? new();

        // Nominatim sends lat/lon as strings: parse with InvariantCulture
        // (the fr-CA culture would expect a comma instead of a dot).
        return brut.Select(r => new GeoResultat(
                r.DisplayName,
                double.Parse(r.Lat, CultureInfo.InvariantCulture),
                double.Parse(r.Lon, CultureInfo.InvariantCulture)))
            .ToList();
    }
}

internal record NominatimDto(
    [property: JsonPropertyName("display_name")] string DisplayName,
    string Lat,
    string Lon);