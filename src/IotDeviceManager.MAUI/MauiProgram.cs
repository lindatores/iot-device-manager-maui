using Microsoft.Extensions.Logging;
using CommunityToolkit.Mvvm.DependencyInjection; // For Ioc
using IotDeviceManager.MAUI.Services;
using IotDeviceManager.MAUI.ViewModels;
using IotDeviceManager.MAUI.Views;

namespace IotDeviceManager.MAUI;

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
        
        // Register services and view models for dependency injection
        builder.Services.AddSingleton<IIoTDeviceService, IoTDeviceService>();
        builder.Services.AddSingleton<ITelemetryService, TelemetryService>();

        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<MainPage>();

        builder.Services.AddTransient<DeviceListViewModel>();
        builder.Services.AddTransient<DeviceListView>();

        builder.Services.AddTransient<DeviceDetailViewModel>();
        builder.Services.AddTransient<DeviceDetailView>();


        return builder.Build();
    }
}