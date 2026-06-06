using Microsoft.Extensions.DependencyInjection;
using Pomidor.ViewModels;
using ReactiveUI;

namespace Pomidor.Services.Navigation;

public class NavigationService(IServiceProvider provider) : ReactiveObject, INavigationService
{
    private ViewModelBase _currentPage = null!;

    public ViewModelBase CurrentPage
    {
        get => _currentPage;
        private set => this.RaiseAndSetIfChanged(ref _currentPage, value);
    }

    public void NavigateTo<TViewModel>() where TViewModel : ViewModelBase
        => CurrentPage = provider.GetRequiredService<TViewModel>();
}
