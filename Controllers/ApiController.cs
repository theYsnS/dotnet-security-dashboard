using Microsoft.AspNetCore.Mvc;
using SecurityDashboard.Models;

[Route("api")]
[ApiController]
public class ApiController : ControllerBase
{
    private readonly IThreatService _threatService;
    private readonly IAlertService _alertService;

    public ApiController(IThreatService threatService, IAlertService alertService)
    {
        _threatService = threatService;
        _alertService = alertService;
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats() => Ok(await _threatService.GetDashboardStatsAsync());

    [HttpGet("events")]
    public async Task<IActionResult> GetEvents([FromQuery] int page = 1) =>
        Ok(await _threatService.GetEventsAsync(page));

    [HttpPost("events")]
    public async Task<IActionResult> CreateEvent([FromBody] SecurityEvent evt)
    {
        var created = await _threatService.CreateEventAsync(evt);
        await _alertService.CheckAndAlert(created);
        return CreatedAtAction(nameof(GetEvents), new { id = created.Id }, created);
    }

    [HttpGet("vulnerabilities")]
    public async Task<IActionResult> GetVulnerabilities([FromQuery] bool openOnly = true) =>
        Ok(await _threatService.GetVulnerabilitiesAsync(openOnly));
}
