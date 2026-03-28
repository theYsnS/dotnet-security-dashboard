using Microsoft.AspNetCore.Mvc;

public class DashboardController : Controller
{
    private readonly IThreatService _threatService;

    public DashboardController(IThreatService threatService) => _threatService = threatService;

    public async Task<IActionResult> Index()
    {
        var stats = await _threatService.GetDashboardStatsAsync();
        return View(stats);
    }
}
