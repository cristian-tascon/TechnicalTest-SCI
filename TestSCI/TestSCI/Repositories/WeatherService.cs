using System.Net.Http.Json;
using System.Text.Json.Serialization;
using TestSCI.Dtos;
using TestSCI.Repositories;


namespace TestSCI.Services;

public sealed class WeatherService : IWeatherService
{
    private const string GeocodingUrl = "https://geocoding-api.open-meteo.com/v1/search";
    private const string ForecastUrl = "https://api.open-meteo.com/v1/forecast";
    private const string CurrentParams ="current=temperature_2m,relative_humidity_2m,wind_speed_10m,weather_code&timezone=auto";
    private readonly HttpClient _http;
    private readonly ILogger<WeatherService> _logger;

    public WeatherService(HttpClient http, ILogger<WeatherService> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<WeatherDto?> GetCurrentWeatherAsync(string city, CancellationToken ct = default)
    {
        // 1) Ciudad -> coordenadas
        var geoUrl = $"{GeocodingUrl}?name={Uri.EscapeDataString(city)}&count=1&language=es&format=json";
        var geo = await _http.GetFromJsonAsync<GeoResponse>(geoUrl, ct);
        var place = geo?.Results?.FirstOrDefault();

        if (place is null)
        {
            _logger.LogInformation("Ciudad '{City}' no encontrada.", city);
            return null;
        }

        // 2) Coordenadas -> clima actual
        var forecastUrl = FormattableString.Invariant(
            $"{ForecastUrl}?latitude={place.Latitude}&longitude={place.Longitude}&{CurrentParams}");

        var forecast = await _http.GetFromJsonAsync<ForecastResponse>(forecastUrl, ct);
        var current = forecast?.Current
            ?? throw new InvalidOperationException("Respuesta inválida de Open-Meteo.");

        return new WeatherDto(
            place.Name,
            place.Country ?? string.Empty,
            place.Latitude,
            place.Longitude,
            current.Temperature,
            current.Humidity,
            current.WindSpeed,
            DescribeWeatherCode(current.WeatherCode),
            current.Time);
    }

    // Códigos WMO simplificados
    private static string DescribeWeatherCode(int code) => code switch
    {
        0 => "Despejado",
        1 or 2 or 3 => "Parcialmente nublado",
        45 or 48 => "Niebla",
        >= 51 and <= 57 => "Llovizna",
        >= 61 and <= 67 => "Lluvia",
        >= 71 and <= 77 => "Nieve",
        >= 80 and <= 82 => "Chubascos",
        >= 95 => "Tormenta eléctrica",
        _ => "Desconocido"
    };

    // ---- Modelos privados que reflejan el JSON de Open-Meteo ----

    private sealed record GeoResponse(
        [property: JsonPropertyName("results")] List<GeoPlace>? Results);

    private sealed record GeoPlace(
        [property: JsonPropertyName("name")] string Name,
        [property: JsonPropertyName("country")] string? Country,
        [property: JsonPropertyName("latitude")] double Latitude,
        [property: JsonPropertyName("longitude")] double Longitude);

    private sealed record ForecastResponse(
        [property: JsonPropertyName("current")] CurrentWeather? Current);

    private sealed record CurrentWeather(
        [property: JsonPropertyName("time")] DateTime Time,
        [property: JsonPropertyName("temperature_2m")] double Temperature,
        [property: JsonPropertyName("relative_humidity_2m")] int Humidity,
        [property: JsonPropertyName("wind_speed_10m")] double WindSpeed,
        [property: JsonPropertyName("weather_code")] int WeatherCode);
}