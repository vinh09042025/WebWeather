using System.Net.Http;
using System.Net.Http.Json;
using WebWeather.Models;

namespace WebWeather.Services;

public class WeatherService : IWeatherService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public WeatherService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _apiKey = config["OpenWeather:ApiKey"] ?? throw new InvalidOperationException("OpenWeather API key not configured.");
    }

    public async Task<WeatherResponse> GetWeatherAsync(string city)
    {
        var url = $"https://api.openweathermap.org/data/2.5/weather?q={Uri.EscapeDataString(city)}&appid={_apiKey}&units=metric&lang=vi";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var weather = await response.Content.ReadFromJsonAsync<WeatherResponse>();
        return weather ?? throw new Exception("Failed to deserialize weather data.");
    }
}
