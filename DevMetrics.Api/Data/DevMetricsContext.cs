using DevMetrics.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace DevMetrics.Api.Data;

public class DevMetricsContext(DbContextOptions<DevMetricsContext> options) : DbContext(options)
{
    public DbSet<Developer> Developers => Set<Developer>();
    public DbSet<DeveloperEvent> Events => Set<DeveloperEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Developer>().HasData(
            new Developer { Id = 1, Name = "Akshansh Yadav", Email = "akshansh@expediator.dev", Team = "Platform" },
            new Developer { Id = 2, Name = "Priya Sharma", Email = "priya@expediator.dev", Team = "Backend" },
            new Developer { Id = 3, Name = "Rohan Mehta", Email = "rohan@expediator.dev", Team = "Frontend" }
        );

        // Seed 60 days of events (1-3 events per day per dev)
        var rng = new Random(42);
        var events = new List<DeveloperEvent>();
        int id = 1;
        var now = DateTime.UtcNow.Date;

        for (int d = 59; d >= 0; d--)
        {
            var date = now.AddDays(-d);
            foreach (var devId in new[] { 1, 2, 3 })
            {
                // Push (0-3)
                for (int i = 0; i < rng.Next(0, 4); i++)
                    events.Add(new DeveloperEvent { Id = id++, DeveloperId = devId, Type = EventType.Push, OccurredAt = date.AddHours(rng.Next(8, 20)) });
                // PR (0-2)
                for (int i = 0; i < rng.Next(0, 3); i++)
                    events.Add(new DeveloperEvent { Id = id++, DeveloperId = devId, Type = EventType.PullRequest, OccurredAt = date.AddHours(rng.Next(9, 18)), DurationHours = rng.NextDouble() * 6 + 0.5 });
                // Deploy (0-1)
                if (rng.Next(3) == 0)
                    events.Add(new DeveloperEvent { Id = id++, DeveloperId = devId, Type = EventType.Deploy, OccurredAt = date.AddHours(rng.Next(10, 17)), DurationHours = rng.NextDouble() * 0.5 + 0.1 });
                // Bug (0-1)
                if (rng.Next(5) == 0)
                    events.Add(new DeveloperEvent { Id = id++, DeveloperId = devId, Type = EventType.BugReport, OccurredAt = date.AddHours(rng.Next(8, 22)) });
            }
        }

        modelBuilder.Entity<DeveloperEvent>().HasData(events);
    }
}
