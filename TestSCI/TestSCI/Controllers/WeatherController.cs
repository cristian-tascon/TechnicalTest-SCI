using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using TestSCI.Dtos;
using TestSCI.Repositories;
using TestSCI.Services;

namespace TestSCI.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class WeatherController : ControllerBase
{
    private readonly IWeatherService _weatherService;

    public WeatherController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    /// <summary>Clima actual de una ciudad (datos de Open-Meteo).</summary>
    /// <param name="city">Nombre de la ciudad, por ejemplo: Cali, Bogotá, Madrid.</param>
    [HttpGet]
    [ProducesResponseType(typeof(WeatherDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status502BadGateway)]
    public async Task<IActionResult> Get([FromQuery, Required] string city, CancellationToken ct)
    {
        try
        {
            var weather = await _weatherService.GetCurrentWeatherAsync(city, ct);
            return weather is null
                ? NotFound(new ProblemDetails { Title = $"Ciudad '{city}' no encontrada." })
                : Ok(weather);
        }
        catch (HttpRequestException)
        {
            return Problem(
                "El servicio externo de clima no está disponible.",
                statusCode: StatusCodes.Status502BadGateway);
        }
    }
}