using System.ComponentModel.DataAnnotations;

namespace WebWeather.Models;

public class CitySearchHistory
{
    public int Id { get; set; }

    [Required]
    public string CityName { get; set; } = string.Empty;

    public DateTime SearchedAt { get; set; } = DateTime.UtcNow;

    public double Temperature { get; set; }

    public string WeatherDescription { get; set; } = string.Empty;
}
