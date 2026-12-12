using WetherApi.Modles;

namespace WetherApi.Service;

public interface IOpenMeteoClient
{
    Task<OpenMeteoResponse?> GetCurrentWeatherAsync(double lat, double lon, CancellationToken cancellationToken = default);
}


public class OpenMeteoClient : IOpenMeteoClient
{
    private readonly HttpClient _httpClient;
    public OpenMeteoClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<OpenMeteoResponse?> GetCurrentWeatherAsync(double lat, double lon, CancellationToken cancellationToken = default)
    {
        var latStr = lat.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var lonStr = lon.ToString(System.Globalization.CultureInfo.InvariantCulture);
        var url = $"v1/forecast?latitude={latStr}&longitude={lonStr}&current_weather=true";
        var responce = await _httpClient.GetAsync(url, cancellationToken);
        responce.EnsureSuccessStatusCode();

        return await responce.Content.ReadFromJsonAsync<OpenMeteoResponse>(cancellationToken: cancellationToken);
    }
}