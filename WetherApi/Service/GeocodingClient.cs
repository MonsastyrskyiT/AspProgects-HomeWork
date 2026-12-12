using WetherApi.Modles;

namespace WetherApi.Service;

public interface IGeocodingClient
{
    Task<CityLocationDto?> FindCityAsync(string city, CancellationToken cancellationToken = default);
}

public class GeocodingClient : IGeocodingClient
{
    private readonly HttpClient _httpClient;
    public GeocodingClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<CityLocationDto?> FindCityAsync(string city, CancellationToken cancellationToken = default)
    {
        // Кирилиця -> шукаємо та повертаємо назви українською, інакше англійською
        var language = city.Any(c => c is >= '\u0400' and <= '\u04FF') ? "uk" : "en";
        var url = $"v1/search?name={Uri.EscapeDataString(city)}&count=1&language={language}&format=json";

        var response = await _httpClient.GetFromJsonAsync<GeocodingResponse>(url, cancellationToken);
        return response?.Results?.FirstOrDefault();
    }
}
