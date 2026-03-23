using Avalonia;
using System;
using Microsoft.Extensions.DependencyInjection;
using prakt.Services;
using prakt.ViewModels;
using TodoApp;

namespace prakt;

class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
    {
        var services = new ServiceCollection();

        services.AddSingleton<IDataService, PostgresDataService>();
        services.AddSingleton<MainWindowViewModel>();

        var serviceProvider = services.BuildServiceProvider();

        // Передаем провайдер в класс App
        App.ServiceProvider = serviceProvider;

        return AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
    }
}