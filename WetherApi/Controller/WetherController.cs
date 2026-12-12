using Microsoft.AspNetCore.Mvc;
using Polly.CircuitBreaker;
using Polly.Timeout;
using WetherApi.Service;

namespace WeatherApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : Controller
    {
        private readonly IOpenMeteoClient _openMeteoClient;
        private readonly IGeocodingClient _geocodingClient;
        public WeatherController(IOpenMeteoClient openMeteoClient, IGeocodingClient geocodingClient)
        {
            _openMeteoClient = openMeteoClient;
            _geocodingClient = geocodingClient;
        }

        // GET api/weather/Odesa
        [HttpGet("{city}")]
        public async Task<IActionResult> GetWeatherByCity(string city, CancellationToken cancellationToken = default)
        {
            try
            {
                var location = await _geocodingClient.FindCityAsync(city.Trim(), cancellationToken);
                if (location is null)
                {
                    return NotFound(new { Error = $"City '{city}' not found" });
                }

                var data = await _openMeteoClient.GetCurrentWeatherAsync(location.Latitude, location.Longitude, cancellationToken);
                if (data is null)
                {
                    return NotFound(new { Error = "No data from weather API" });
                }

                return Ok(new
                {
                    City = location.Name,
                    location.Country,
                    Coordinates = new { location.Latitude, location.Longitude },
                    data.Timezone,
                    TemperatureCelsius = data.CurrenWeather.Temperature,
                    WindSpeedKmh = data.CurrenWeather.WindSpeed,
                    MeasuredAt = data.CurrenWeather.Time
                });
            }
            catch (BrokenCircuitException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new { Error = "Circuit breaker is open, try again later" });
            }
            catch (TimeoutRejectedException)
            {
                return StatusCode(StatusCodes.Status504GatewayTimeout, new { Error = "Open-Meteo did not respond in time" });
            }
            catch (HttpRequestException ex)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new { Error = "No connection to Open-Meteo", Details = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetWeather(
            [FromQuery] double lat = 46.4825,
            [FromQuery] double lon = 30.7233,
            CancellationToken cancellationToken = default
        )
        {
            try
            {
                var data = await _openMeteoClient.GetCurrentWeatherAsync(lat, lon, cancellationToken);
                if(data is null)
                {
                    return NotFound("Error, no data from API");
                }
                return Ok(new
                {
                    Source = "Open-Meteo Real Api",
                    Coordinates = new { data.Latitude, data.Longitude },
                    data.Timezone,
                    TemperatureCelsius = data.CurrenWeather.Temperature,
                    WindSpeedKmh = data.CurrenWeather.WindSpeed,
                    MeasuredAt = data.CurrenWeather.Time
                });
            }
            catch (BrokenCircuitException)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable, new
                {
                    Error = "Circuit Breacker is open: weather service didn`t work"
                });
            }
            catch(HttpRequestException ex)
            {
                return StatusCode(StatusCodes.Status502BadGateway, new
                {
                    Error = "No conect to Open-Meteo",
                    Details = ex.Message
                });
            }
        }
    }
}