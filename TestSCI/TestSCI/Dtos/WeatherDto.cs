namespace TestSCI.Dtos
{
    public sealed record WeatherDto(
     string City,
     string Country,
     double Latitude,
     double Longitude,
     double TemperatureCelsius,
     int HumidityPercent,
     double WindSpeedKmh,
     string Condition,
     DateTime ObservedAt);
}
