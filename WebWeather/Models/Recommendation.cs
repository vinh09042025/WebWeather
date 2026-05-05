namespace WebWeather.Models;

public class Recommendation
{
    public string Message { get; set; } = string.Empty;
    public string Icon { get; set; } = "bi-info-circle"; // Bootstrap icons

    public static Recommendation GetRecommendation(WeatherResponse weather)
    {
        var temp = weather.Main.Temperature;
        var desc = weather.Weather.FirstOrDefault()?.Main.ToLower() ?? "";

        if (desc.Contains("rain"))
            return new Recommendation { Message = "Trời đang mưa, nhớ mang theo ô nhé!", Icon = "bi-umbrella" };

        if (temp < 10)
            return new Recommendation { Message = "Trời lạnh quá, hãy mặc áo khoác dày!", Icon = "bi-thermometer-snow" };

        if (temp > 30)
            return new Recommendation { Message = "Trời nóng, hãy uống nhiều nước và mặc đồ mát mẻ.", Icon = "bi-sun" };

        if (desc.Contains("cloud"))
            return new Recommendation { Message = "Trời nhiều mây, thời tiết khá dễ chịu.", Icon = "bi-cloud" };

        return new Recommendation { Message = "Thời tiết ổn định, chúc bạn một ngày tốt lành!", Icon = "bi-check-circle" };
    }
}
