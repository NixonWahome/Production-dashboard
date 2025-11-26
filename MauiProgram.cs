using Microsoft.Extensions.Logging;
using ProductivityDashboard.Services;
using ProductivityDashboard.ViewModels;
using ProductivityDashboard.Views;

namespace ProductivityDashboard;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Register Services
        builder.Services.AddSingleton<IProductivityService, ProductivityService>();
        builder.Services.AddSingleton<IWeatherService, WeatherService>();
        
        // Register ViewModels
        builder.Services.AddTransient<DashboardViewModel>();
        
        // Register Views
        builder.Services.AddTransient<DashboardPage>();

        return builder.Build();
    }
}