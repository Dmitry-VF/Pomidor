using System.Windows.Input;
using Pomidor.Services.Navigation;
using Pomidor.ViewModels.Pages;
using ReactiveUI;

namespace Pomidor.ViewModels;

public class MainWindowViewModel(INavigationService navigation) : ViewModelBase
{
    public INavigationService Navigation { get; } = navigation;

    public ICommand GoToTimer { get; } = ReactiveCommand.Create(() => navigation.NavigateTo<TimerPageViewModel>());
    public ICommand GoToQueues { get; } = ReactiveCommand.Create(() => navigation.NavigateTo<QueuesPageViewModel>());
    public ICommand GoToHistory { get; } = ReactiveCommand.Create(() => navigation.NavigateTo<HistoryPageViewModel>());
    public ICommand GoToSettings { get; } = ReactiveCommand.Create(() => navigation.NavigateTo<SettingsPageViewModel>());
}
