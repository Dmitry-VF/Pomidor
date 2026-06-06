using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Pomidor.Services.Database;
using Pomidor.Services.Navigation;
using Pomidor.Services.Settings;
using Pomidor.ViewModels;
using Pomidor.ViewModels.Pages;
using Pomidor.Views;

namespace Pomidor;

public partial class App : Application
{
    public static IServiceProvider Services { get; private set; } = null!;

    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        var collection = new ServiceCollection();
        ConfigureServices(collection);
        Services = collection.BuildServiceProvider();

        var db = Services.GetRequiredService<DatabaseService>();
        db.Initialize();

        var nav = Services.GetRequiredService<INavigationService>();
        nav.NavigateTo<TimerPageViewModel>();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new MainWindow
            {
                DataContext = Services.GetRequiredService<MainWindowViewModel>()
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void ConfigureServices(IServiceCollection s)
    {
        s.AddSingleton<DatabaseService>();
        s.AddSingleton<ISettingsService, SettingsService>();
        s.AddSingleton<INavigationService, NavigationService>();

        s.AddSingleton<MainWindowViewModel>();
        s.AddTransient<TimerPageViewModel>();
        s.AddTransient<QueuesPageViewModel>();
        s.AddTransient<HistoryPageViewModel>();
        s.AddTransient<SettingsPageViewModel>();
    }
}
