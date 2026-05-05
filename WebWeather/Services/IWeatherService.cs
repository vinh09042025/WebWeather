using System.Threading.Tasks;

namespace WebWeather.Services
{
    public interface IWeatherService
    {
        Task<Models.WeatherResponse> GetWeatherAsync(string city);
    }
}