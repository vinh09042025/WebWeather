using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WebWeather.Data;
using WebWeather.Models;
using WebWeather.Services;

namespace WebWeather.Pages;

public class IndexModel : PageModel
{
    private readonly IWeatherService _weatherService;
    private readonly ApplicationDbContext _context;

    public IndexModel(IWeatherService weatherService, ApplicationDbContext context)
    {
        _weatherService = weatherService;
        _context = context;
    }

    [BindProperty(SupportsGet = true)]
    public string? City { get; set; }

    public WeatherResponse? Weather { get; set; }
    public Recommendation? Recommendation { get; set; }
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        if (string.IsNullOrWhiteSpace(City)) return;

        try
        {
            Weather = await _weatherService.GetWeatherAsync(City);
            Recommendation = Recommendation.GetRecommendation(Weather);

            // Save history
            _context.SearchHistories.Add(new CitySearchHistory
            {
                CityName = Weather.CityName,
                Temperature = Weather.Main.Temperature,
                WeatherDescription = Weather.Weather.FirstOrDefault()?.Description ?? "",
                SearchedAt = DateTime.Now
            });
            await _context.SaveChangesAsync();
        }
        catch (Exception)
        {
            ErrorMessage = "Không tìm thấy thành phố hoặc có lỗi xảy ra.";
        }
    }
}