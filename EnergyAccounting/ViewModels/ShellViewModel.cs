using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnergyAccounting.Services;

namespace EnergyAccounting.ViewModels
{
    public partial class ShellViewModel : ObservableObject
    {
        private readonly INavigationService _navigationService;

        public ObservableObject? CurrentViewModel => _navigationService.CurrentViewModel;
        public bool CanGoBack => _navigationService.CanGoBack;

        public ShellViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
            if (_navigationService is INotifyPropertyChanged npc)
            {
                npc.PropertyChanged += (s, e) =>
                {
                    if (e.PropertyName == nameof(INavigationService.CurrentViewModel))
                        OnPropertyChanged(nameof(CurrentViewModel));
                    if (e.PropertyName == nameof(INavigationService.CanGoBack))
                        OnPropertyChanged(nameof(CanGoBack));
                };
            }
        }

        [RelayCommand]
        private void NavigateHome() => _navigationService.NavigateTo<MainViewModel>();

        [RelayCommand]
        private void NavigateAdd() => _navigationService.NavigateTo<ReadingEditViewModel>(null);

        [RelayCommand]
        private void GoBack() => _navigationService.GoBack();
    }
}
