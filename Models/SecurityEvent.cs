namespace SecurityDashboard.Models;

public enum Severity { Critical, High, Medium, Low, Info }
public enum EventType { Intrusion, Malware, Authentication, NetworkAnomaly, Vulnerability, SystemAlert }

public class SecurityEvent
{
    public int Id { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public EventType Type { get; set; }
    public Severity Severity { get; set; }
    public string Source { get; set; } = "";
    public string SourceIp { get; set; } = "";
    public string Description { get; set; } = "";
    public bool IsResolved { get; set; } = false;
    public string? AssignedTo { get; set; }
}

public class Vulnerability
{
    public int Id { get; set; }
    public string CveId { get; set; } = "";
    public string Title { get; set; } = "";
    public Severity Severity { get; set; }
    public string AffectedSystem { get; set; } = "";
    public bool IsPatched { get; set; } = false;
    public DateTime DiscoveredAt { get; set; } = DateTime.UtcNow;
}

public class AlertRule
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public EventType TriggerType { get; set; }
    public Severity MinSeverity { get; set; } = Severity.High;
    public bool IsActive { get; set; } = true;
    public string NotifyEmail { get; set; } = "";
}

public class DashboardStats
{
    public int TotalEvents { get; set; }
    public int CriticalEvents { get; set; }
    public int UnresolvedEvents { get; set; }
    public int OpenVulnerabilities { get; set; }
    public int ActiveAlerts { get; set; }
    public Dictionary<string, int> EventsByType { get; set; } = new();
    public Dictionary<string, int> EventsBySeverity { get; set; } = new();
    public List<SecurityEvent> RecentEvents { get; set; } = new();
}
