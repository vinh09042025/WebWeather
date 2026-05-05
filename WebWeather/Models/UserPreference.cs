using System.ComponentModel.DataAnnotations;

namespace WebWeather.Models;

public class UserPreference
{
    public int Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty; // placeholder for future auth

    public string PreferredUnit { get; set; } = "Metric"; // Metric or Imperial

    public bool ReceiveNotifications { get; set; } = false;
}
