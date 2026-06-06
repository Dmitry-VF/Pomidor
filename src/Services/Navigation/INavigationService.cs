using Pomidor.ViewModels;

namespace Pomidor.Services.Navigation;

public interface INavigationService
{
    ViewModelBase CurrentPage { get; }
    void NavigateTo<TViewModel>() where TViewModel : ViewModelBase;
}
