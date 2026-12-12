using System.Text.Json.Serialization;

namespace WetherApi.Modles;

public record GeocodingResponse(
    [property: JsonPropertyName("results")] List<CityLocationDto>? Results
);

public record CityLocationDto(
    [property: JsonPropertyName("name")] string Name,
    [property: JsonPropertyName("country")] string? Country,
    [property: JsonPropertyName("latitude")] double Latitude,
    [property: JsonPropertyName("longitude")] double Longitude
);
