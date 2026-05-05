using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using WebWeather.Data;
using WebWeather.Models;

namespace WebWeather.Pages;

public class HistoryModel : PageModel
{
    private readonly ApplicationDbContext _context;

    public HistoryModel(ApplicationDbContext context)
    {
        _context = context;
    }

    public List<CitySearchHistory> SearchHistory { get; set; } = new();

    public async Task OnGetAsync()
    {
        SearchHistory = await _context.SearchHistories
            .OrderByDescending(h => h.SearchedAt)
            .Take(20)
            .ToListAsync();
    }
}
