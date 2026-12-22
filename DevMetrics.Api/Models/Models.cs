namespace DevMetrics.Api.Models;

public enum EventType { Push, PullRequest, Deploy, BugReport }

public class Developer
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string Team { get; set; } = "";
}

public class DeveloperEvent
{
    public int Id { get; set; }
    public int DeveloperId { get; set; }
    public Developer Developer { get; set; } = null!;
    public EventType Type { get; set; }
    public DateTime OccurredAt { get; set; }
    public string? Metadata { get; set; }
    public double? DurationHours { get; set; } // for PR merge time, deploy duration
}

public class MetricSummary
{
    public int TotalCommits { get; set; }
    public double AvgPrTimeHours { get; set; }
    public double DeployFrequencyPerDay { get; set; }
    public double BugRate { get; set; }
    public DateTime From { get; set; }
    public DateTime To { get; set; }
}

public class DailyMetric
{
    public DateTime Date { get; set; }
    public int Commits { get; set; }
    public int PullRequests { get; set; }
    public int Deploys { get; set; }
    public int BugReports { get; set; }
}

public class DeveloperBreakdown
{
    public Developer Developer { get; set; } = null!;
    public int Commits { get; set; }
    public int PullRequests { get; set; }
    public int Deploys { get; set; }
    public int BugReports { get; set; }
    public double AvgPrTimeHours { get; set; }
}

public class IngestEventRequest
{
    public int DeveloperId { get; set; }
    public EventType Type { get; set; }
    public DateTime OccurredAt { get; set; }
    public string? Metadata { get; set; }
    public double? DurationHours { get; set; }
}
