using DevMetrics.Api.Data;
using DevMetrics.Api.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DevMetricsContext>(opt =>
    opt.UseSqlite("Data Source=DevMetrics.db"));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(opt =>
    opt.AddDefaultPolicy(p => p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

// Apply migrations and seed
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DevMetricsContext>();
    db.Database.EnsureCreated();
}

app.UseCors();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// GET /api/metrics/summary
app.MapGet("/api/metrics/summary", async (DevMetricsContext db, DateTime? from, DateTime? to) =>
{
    var end = to ?? DateTime.UtcNow;
    var start = from ?? end.AddDays(-30);

    var events = await db.Events
        .Where(e => e.OccurredAt >= start && e.OccurredAt <= end)
        .ToListAsync();

    var prs = events.Where(e => e.Type == EventType.PullRequest).ToList();
    var deploys = events.Where(e => e.Type == EventType.Deploy).ToList();
    var bugs = events.Where(e => e.Type == EventType.BugReport).ToList();
    var pushes = events.Where(e => e.Type == EventType.Push).ToList();

    double days = Math.Max(1, (end - start).TotalDays);

    return Results.Ok(new MetricSummary
    {
        TotalCommits = pushes.Count,
        AvgPrTimeHours = prs.Any() ? prs.Average(p => p.DurationHours ?? 0) : 0,
        DeployFrequencyPerDay = deploys.Count / days,
        BugRate = pushes.Count > 0 ? (double)bugs.Count / pushes.Count : 0,
        From = start,
        To = end,
    });
});

// GET /api/metrics/daily
app.MapGet("/api/metrics/daily", async (DevMetricsContext db, DateTime? from, DateTime? to) =>
{
    var end = to ?? DateTime.UtcNow;
    var start = from ?? end.AddDays(-30);

    var events = await db.Events
        .Where(e => e.OccurredAt >= start && e.OccurredAt <= end)
        .ToListAsync();

    var daily = events
        .GroupBy(e => e.OccurredAt.Date)
        .OrderBy(g => g.Key)
        .Select(g => new DailyMetric
        {
            Date = g.Key,
            Commits = g.Count(e => e.Type == EventType.Push),
            PullRequests = g.Count(e => e.Type == EventType.PullRequest),
            Deploys = g.Count(e => e.Type == EventType.Deploy),
            BugReports = g.Count(e => e.Type == EventType.BugReport),
        });

    return Results.Ok(daily);
});

// POST /api/events
app.MapPost("/api/events", async (DevMetricsContext db, IngestEventRequest req) =>
{
    var ev = new DeveloperEvent
    {
        DeveloperId = req.DeveloperId,
        Type = req.Type,
        OccurredAt = req.OccurredAt == default ? DateTime.UtcNow : req.OccurredAt,
        Metadata = req.Metadata,
        DurationHours = req.DurationHours,
    };
    db.Events.Add(ev);
    await db.SaveChangesAsync();
    return Results.Created($"/api/events/{ev.Id}", ev);
});

// GET /api/developers
app.MapGet("/api/developers", async (DevMetricsContext db) =>
{
    var devs = await db.Developers.ToListAsync();
    var allEvents = await db.Events.ToListAsync();

    var result = devs.Select(dev =>
    {
        var evts = allEvents.Where(e => e.DeveloperId == dev.Id).ToList();
        var prs = evts.Where(e => e.Type == EventType.PullRequest).ToList();
        return new DeveloperBreakdown
        {
            Developer = dev,
            Commits = evts.Count(e => e.Type == EventType.Push),
            PullRequests = prs.Count,
            Deploys = evts.Count(e => e.Type == EventType.Deploy),
            BugReports = evts.Count(e => e.Type == EventType.BugReport),
            AvgPrTimeHours = prs.Any() ? prs.Average(p => p.DurationHours ?? 0) : 0,
        };
    });

    return Results.Ok(result);
});

// GET /api/developers/{id}/breakdown
app.MapGet("/api/developers/{id}/breakdown", async (DevMetricsContext db, int id, DateTime? from, DateTime? to) =>
{
    var dev = await db.Developers.FindAsync(id);
    if (dev is null) return Results.NotFound();

    var end = to ?? DateTime.UtcNow;
    var start = from ?? end.AddDays(-30);

    var evts = await db.Events
        .Where(e => e.DeveloperId == id && e.OccurredAt >= start && e.OccurredAt <= end)
        .ToListAsync();

    var prs = evts.Where(e => e.Type == EventType.PullRequest).ToList();
    var daily = evts
        .GroupBy(e => e.OccurredAt.Date)
        .OrderBy(g => g.Key)
        .Select(g => new DailyMetric
        {
            Date = g.Key,
            Commits = g.Count(e => e.Type == EventType.Push),
            PullRequests = g.Count(e => e.Type == EventType.PullRequest),
            Deploys = g.Count(e => e.Type == EventType.Deploy),
            BugReports = g.Count(e => e.Type == EventType.BugReport),
        });

    return Results.Ok(new
    {
        Developer = dev,
        Summary = new DeveloperBreakdown
        {
            Developer = dev,
            Commits = evts.Count(e => e.Type == EventType.Push),
            PullRequests = prs.Count,
            Deploys = evts.Count(e => e.Type == EventType.Deploy),
            BugReports = evts.Count(e => e.Type == EventType.BugReport),
            AvgPrTimeHours = prs.Any() ? prs.Average(p => p.DurationHours ?? 0) : 0,
        },
        Daily = daily,
    });
});

app.Run();
