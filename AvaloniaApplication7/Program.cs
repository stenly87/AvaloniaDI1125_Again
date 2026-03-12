using Avalonia;
using System;
using AvaloniaApplication7.ViewModels;
using AvaloniaApplication7.Views;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace AvaloniaApplication7;

sealed class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static void Main(string[] args)
    {
        var host = Host.CreateDefaultBuilder().ConfigureServices(s =>
        {
            s.AddTransient<MainWindowViewModel>();
            s.AddTransient<MainWindow>();
            s.AddTransient<PersonEditViewModel>();
            s.AddTransient<PersonEditWindow>();
            s.AddSingleton<IPersonRepository, PersonRepository>();
            s.AddTransient<IStatisticsService, StatisticsService>();
        }).Build();
        
        
        
        BuildAvaloniaApp(host.Services)
            .StartWithClassicDesktopLifetime(args);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp(IServiceProvider provider)
        => AppBuilder.Configure(()=>new App(provider))
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace();
}