using Microsoft.EntityFrameworkCore;
using SecurityDashboard.Models;

public interface IThreatService
{
    Task<DashboardStats> GetDashboardStatsAsync();
    Task<List<SecurityEvent>> GetEventsAsync(int page = 1, int pageSize = 50);
    Task<SecurityEvent> CreateEventAsync(SecurityEvent evt);
    Task<bool> ResolveEventAsync(int id);
    Task<List<Vulnerability>> GetVulnerabilitiesAsync(bool openOnly = true);
}

public class ThreatService : IThreatService
{
    private readonly SecurityDbContext _db;

    public ThreatService(SecurityDbContext db) => _db = db;

    public async Task<DashboardStats> GetDashboardStatsAsync()
    {
        var events = await _db.SecurityEvents.ToListAsync();
        return new DashboardStats
        {
            TotalEvents = events.Count,
            CriticalEvents = events.Count(e => e.Severity == Severity.Critical),
            UnresolvedEvents = events.Count(e => !e.IsResolved),
            OpenVulnerabilities = await _db.Vulnerabilities.CountAsync(v => !v.IsPatched),
            ActiveAlerts = await _db.AlertRules.CountAsync(a => a.IsActive),
            EventsByType = events.GroupBy(e => e.Type.ToString())
                .ToDictionary(g => g.Key, g => g.Count()),
            EventsBySeverity = events.GroupBy(e => e.Severity.ToString())
                .ToDictionary(g => g.Key, g => g.Count()),
            RecentEvents = events.OrderByDescending(e => e.Timestamp).Take(10).ToList()
        };
    }

    public async Task<List<SecurityEvent>> GetEventsAsync(int page, int pageSize)
    {
        return await _db.SecurityEvents
            .OrderByDescending(e => e.Timestamp)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<SecurityEvent> CreateEventAsync(SecurityEvent evt)
    {
        _db.SecurityEvents.Add(evt);
        await _db.SaveChangesAsync();
        return evt;
    }

    public async Task<bool> ResolveEventAsync(int id)
    {
        var evt = await _db.SecurityEvents.FindAsync(id);
        if (evt == null) return false;
        evt.IsResolved = true;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<Vulnerability>> GetVulnerabilitiesAsync(bool openOnly)
    {
        var query = _db.Vulnerabilities.AsQueryable();
        if (openOnly) query = query.Where(v => !v.IsPatched);
        return await query.OrderByDescending(v => v.Severity).ToListAsync();
    }
}
