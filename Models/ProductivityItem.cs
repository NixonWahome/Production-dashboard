namespace ProductivityDashboard.Models;

public class ProductivityItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime? CompletedAt { get; set; }
    public bool IsCompleted => CompletedAt.HasValue;
    public TimeSpan TimeSpent { get; set; }
    public Priority Priority { get; set; }
    public string Category { get; set; } = "General";
}

public enum Priority
{
    Low,
    Medium,
    High,
    Critical
}

public class WeatherData
{
    public string Location { get; set; } = string.Empty;
    public double Temperature { get; set; }
    public string Condition { get; set; } = string.Empty;
    public string Icon { get; set; } = "☀️";
    public double Humidity { get; set; }
    public double WindSpeed { get; set; }
}

public class DashboardStats
{
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int PendingTasks { get; set; }
    public double ProductivityScore { get; set; }
    public TimeSpan TotalTimeSpent { get; set; }
    public List<DailyProductivity> WeeklyTrend { get; set; } = new();
}

public class DailyProductivity
{
    public string Day { get; set; } = string.Empty;
    public double Score { get; set; }
    public int CompletedTasks { get; set; }
}