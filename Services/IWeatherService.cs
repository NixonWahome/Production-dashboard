using ProductivityDashboard.Models;

namespace ProductivityDashboard.Services;

public interface IWeatherService
{
    Task<WeatherData> GetCurrentWeatherAsync();
}

public class WeatherService : IWeatherService
{
    public Task<WeatherData> GetCurrentWeatherAsync()
    {
        var weather = new WeatherData
        {
            Location = "New York",
            Temperature = 22.5,
            Condition = "Partly Cloudy",
            Icon = "⛅",
            Humidity = 65.0,
            WindSpeed = 12.3
        };

        return Task.FromResult(weather);
    }
}