using Microsoft.EntityFrameworkCore;
using SecurityDashboard.Models;

public class SecurityDbContext : DbContext
{
    public SecurityDbContext(DbContextOptions<SecurityDbContext> options) : base(options) { }

    public DbSet<SecurityEvent> SecurityEvents => Set<SecurityEvent>();
    public DbSet<Vulnerability> Vulnerabilities => Set<Vulnerability>();
    public DbSet<AlertRule> AlertRules => Set<AlertRule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SecurityEvent>().HasIndex(e => e.Timestamp);
        modelBuilder.Entity<SecurityEvent>().HasIndex(e => e.Severity);
        modelBuilder.Entity<Vulnerability>().HasIndex(v => v.CveId).IsUnique();
    }
}
