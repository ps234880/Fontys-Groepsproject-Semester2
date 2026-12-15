using Dashboard_Sales_Dev.Logic.Models;
using Dashboard_Sales_Dev.Logic.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Dashboard_Sales_Dev.Pages;

public class StatisticsModel : PageModel
{
    private readonly StatisticsService _statisticsService;

    public StatisticsModel(StatisticsService statisticsService)
    {
        _statisticsService = statisticsService;
    }

    public DealStatistics Stats { get; private set; } = default!;

    public void OnGet()
    {
        Stats = _statisticsService.Get();
    }
}
