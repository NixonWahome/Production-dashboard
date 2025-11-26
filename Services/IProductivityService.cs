using ProductivityDashboard.Models;

namespace ProductivityDashboard.Services;

public interface IProductivityService
{
    Task<List<ProductivityItem>> GetTasksAsync();
    Task AddTaskAsync(ProductivityItem task);
    Task UpdateTaskAsync(ProductivityItem task);
    Task DeleteTaskAsync(string id);
    Task<List<ProductivityItem>> GetTodayTasksAsync();
    Task<DashboardStats> GetDashboardStatsAsync();
}