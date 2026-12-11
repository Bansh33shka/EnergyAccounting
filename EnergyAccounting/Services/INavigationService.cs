using CommunityToolkit.Mvvm.ComponentModel;

namespace EnergyAccounting.Services
{
    public interface INavigationService
    {
        ObservableObject? CurrentViewModel { get; }
        bool CanGoBack { get; }
        void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : ObservableObject;
        void GoBack();
    }
}
