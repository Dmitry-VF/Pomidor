using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Pomidor.Services.Database;
using Pomidor.Services.Navigation;
using Pomidor.Services.OAuth;
using Pomidor.Services.Settings;
using Pomidor.Services.YandexTracker;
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

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            var token   = db.GetSettingSync(SettingsKeys.YandexToken);
            var orgId   = db.GetSettingSync(SettingsKeys.YandexOrgId);
            var orgType = db.GetSettingSync(SettingsKeys.YandexOrgIdType);

            if (string.IsNullOrEmpty(token) || string.IsNullOrEmpty(orgId))
            {
                var onboardingVm  = Services.GetRequiredService<OnboardingWindowViewModel>();
                var onboardingWin = new OnboardingWindow { DataContext = onboardingVm };

                // Pre-fill saved credentials so re-auth is painless
                onboardingVm.ClientId     = db.GetSettingSync(SettingsKeys.YandexClientId)     ?? "";
                onboardingVm.ClientSecret = db.GetSettingSync(SettingsKeys.YandexClientSecret) ?? "";
                onboardingVm.OrgId        = db.GetSettingSync(SettingsKeys.YandexOrgId)        ?? "";

                onboardingVm.AuthCompleted += (_, _) =>
                {
                    var nav = Services.GetRequiredService<INavigationService>();
                    nav.NavigateTo<TimerPageViewModel>();
                    var mainWin = new MainWindow
                    {
                        DataContext = Services.GetRequiredService<MainWindowViewModel>()
                    };
                    desktop.MainWindow = mainWin;
                    mainWin.Show();
                    onboardingWin.Close();
                };

                desktop.MainWindow = onboardingWin;
            }
            else
            {
                var type = orgType == "connect" ? OrgIdType.Connect : OrgIdType.Cloud;
                Services.GetRequiredService<IYandexTrackerClient>().Configure(token, orgId, type);

                var nav = Services.GetRequiredService<INavigationService>();
                nav.NavigateTo<TimerPageViewModel>();
                desktop.MainWindow = new MainWindow
                {
                    DataContext = Services.GetRequiredService<MainWindowViewModel>()
                };
            }
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static void ConfigureServices(IServiceCollection s)
    {
        s.AddSingleton<DatabaseService>();
        s.AddSingleton<ISettingsService, SettingsService>();
        s.AddSingleton<INavigationService, NavigationService>();
        s.AddSingleton<IYandexTrackerClient, YandexTrackerClient>();
        s.AddSingleton<IOAuthService, YandexOAuthService>();

        s.AddSingleton<MainWindowViewModel>();
        s.AddTransient<OnboardingWindowViewModel>();
        s.AddTransient<TimerPageViewModel>();
        s.AddTransient<QueuesPageViewModel>();
        s.AddTransient<HistoryPageViewModel>();
        s.AddTransient<SettingsPageViewModel>();
    }
}
