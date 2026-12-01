using TestSCI.Dtos;

namespace TestSCI.Repositories
{
    public interface IWeatherService
    {
        Task<WeatherDto?> GetCurrentWeatherAsync(string city, CancellationToken ct = default);
    }
}
