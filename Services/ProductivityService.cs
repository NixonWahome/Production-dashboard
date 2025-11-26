using ProductivityDashboard.Models;

namespace ProductivityDashboard.Services;

public class ProductivityService : IProductivityService
{
    private List<ProductivityItem> _tasks = new();

    public ProductivityService()
    {
        InitializeSampleData();
    }

    private void InitializeSampleData()
    {
        _tasks = new List<ProductivityItem>
        {
            new() { 
                Title = "Complete MAUI App", 
                Description = "Finish the productivity dashboard", 
                Priority = Priority.High, 
                Category = "Development" 
            },
            new() { 
                Title = "Team Meeting", 
                Description = "Weekly sync with development team", 
                Priority = Priority.Medium, 
                Category = "Meeting" 
            },
            new() { 
                Title = "Code Review", 
                Description = "Review PR for new features", 
                Priority = Priority.High, 
                Category = "Development" 
            },
            new() { 
                Title = "Documentation", 
                Description = "Update project documentation", 
                Priority = Priority.Low, 
                Category = "Documentation" 
            },
            new() { 
                Title = "Learn .NET MAUI", 
                Description = "Study MAUI patterns and best practices", 
                Priority = Priority.High, 
                Category = "Learning" 
            }
        };
    }

    public Task<List<ProductivityItem>> GetTasksAsync() => Task.FromResult(_tasks);

    public Task AddTaskAsync(ProductivityItem task)
    {
        _tasks.Add(task);
        return Task.CompletedTask;
    }

    public Task UpdateTaskAsync(ProductivityItem task)
    {
        var existing = _tasks.FirstOrDefault(t => t.Id == task.Id);
        if (existing != null)
        {
            _tasks.Remove(existing);
            _tasks.Add(task);
        }
        return Task.CompletedTask;
    }

    public Task DeleteTaskAsync(string id)
    {
        var task = _tasks.FirstOrDefault(t => t.Id == id);
        if (task != null)
            _tasks.Remove(task);
        return Task.CompletedTask;
    }

    public Task<List<ProductivityItem>> GetTodayTasksAsync()
    {
        return Task.FromResult(_tasks.Where(t => !t.IsCompleted).Take(3).ToList());
    }

    public Task<DashboardStats> GetDashboardStatsAsync()
    {
        var stats = new DashboardStats
        {
            TotalTasks = _tasks.Count,
            CompletedTasks = 2, // Simulating some completed tasks
            PendingTasks = _tasks.Count - 2,
            ProductivityScore = 75.5,
            TotalTimeSpent = TimeSpan.FromHours(28.5)
        };

        // Generate weekly trend
        var days = new[] { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
        var scores = new[] { 65.2, 72.8, 80.1, 75.5, 82.3, 45.1, 60.7 };
        var completed = new[] { 8, 10, 12, 9, 14, 4, 6 };
        
        stats.WeeklyTrend = days.Select((day, index) => new DailyProductivity
        {
            Day = day,
            Score = scores[index],
            CompletedTasks = completed[index]
        }).ToList();

        return Task.FromResult(stats);
    }
}