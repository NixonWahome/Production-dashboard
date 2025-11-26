using ProductivityDashboard.Models;
using ProductivityDashboard.Services;
using System.Collections.ObjectModel;

namespace ProductivityDashboard.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    private readonly IProductivityService _productivityService;
    private readonly IWeatherService _weatherService;

    public DashboardViewModel(IProductivityService productivityService, IWeatherService weatherService)
    {
        _productivityService = productivityService;
        _weatherService = weatherService;
        Title = "Dashboard";
        
        Task.Run(InitializeAsync);
    }

    public ObservableCollection<ProductivityItem> TodayTasks { get; } = new();
    public ObservableCollection<DailyProductivity> WeeklyTrend { get; } = new();

    private DashboardStats _stats = new();
    public DashboardStats Stats
    {
        get => _stats;
        set => SetProperty(ref _stats, value);
    }

    private WeatherData _weather = new();
    public WeatherData Weather
    {
        get => _weather;
        set => SetProperty(ref _weather, value);
    }

    private async Task InitializeAsync()
    {
        IsBusy = true;

        try
        {
            // Load data in parallel
            var tasksTask = _productivityService.GetTodayTasksAsync();
            var statsTask = _productivityService.GetDashboardStatsAsync();
            var weatherTask = _weatherService.GetCurrentWeatherAsync();

            await Task.WhenAll(tasksTask, statsTask, weatherTask);

            TodayTasks.Clear();
            foreach (var task in tasksTask.Result)
            {
                TodayTasks.Add(task);
            }

            Stats = statsTask.Result;
            WeeklyTrend.Clear();
            foreach (var day in statsTask.Result.WeeklyTrend)
            {
                WeeklyTrend.Add(day);
            }

            Weather = weatherTask.Result;
        }
        finally
        {
            IsBusy = false;
        }
    }

    public async void RefreshData()
    {
        await InitializeAsync();
    }
}