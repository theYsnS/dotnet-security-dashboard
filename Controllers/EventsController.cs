using Microsoft.AspNetCore.Mvc;
using SecurityDashboard.Models;

public class EventsController : Controller
{
    private readonly IThreatService _threatService;

    public EventsController(IThreatService threatService) => _threatService = threatService;

    public async Task<IActionResult> Index(int page = 1)
    {
        var events = await _threatService.GetEventsAsync(page);
        return View(events);
    }

    [HttpPost]
    public async Task<IActionResult> Resolve(int id)
    {
        await _threatService.ResolveEventAsync(id);
        return RedirectToAction("Index");
    }
}
