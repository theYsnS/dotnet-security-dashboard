using SecurityDashboard.Models;
using Microsoft.EntityFrameworkCore;

public interface IAlertService
{
    Task CheckAndAlert(SecurityEvent evt);
    Task<List<AlertRule>> GetRulesAsync();
}

public class AlertService : IAlertService
{
    private readonly SecurityDbContext _db;

    public AlertService(SecurityDbContext db) => _db = db;

    public async Task CheckAndAlert(SecurityEvent evt)
    {
        var rules = await _db.AlertRules
            .Where(r => r.IsActive && r.TriggerType == evt.Type && evt.Severity <= r.MinSeverity)
            .ToListAsync();

        foreach (var rule in rules)
        {
            Console.WriteLine($"[ALERT] Rule '{rule.Name}' triggered: {evt.Description}");
        }
    }

    public async Task<List<AlertRule>> GetRulesAsync()
    {
        return await _db.AlertRules.ToListAsync();
    }
}
