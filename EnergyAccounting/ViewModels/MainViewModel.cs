using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnergyAccounting.Models;
using EnergyAccounting.Services;

namespace EnergyAccounting.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IDataService _dataService;
        private readonly INavigationService _navigationService;
        private readonly IDialogService _dialogService;

        public ObservableCollection<MeterReading> Readings => _dataService.Readings;
        public decimal TotalAmount => Readings.Sum(r => r.Amount);

        [ObservableProperty]
        private MeterReading? selectedReading;

        public MainViewModel(IDataService dataService, INavigationService navigationService, IDialogService dialogService)
        {
            _dataService = dataService;
            _navigationService = navigationService;
            _dialogService = dialogService;

            Readings.CollectionChanged += (s, e) => OnPropertyChanged(nameof(TotalAmount));
        }

        [RelayCommand]
        private void AddReading()
        {
            _navigationService.NavigateTo<ReadingEditViewModel>(null);
        }

        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private void EditReading(MeterReading? item)
        {
            var target = item ?? SelectedReading;
            if (target != null)
            {
                _navigationService.NavigateTo<ReadingEditViewModel>(target);
            }
        }

        [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
        private void DeleteReading(MeterReading? item)
        {
            var target = item ?? SelectedReading;
            if (target == null) return;

            if (_dialogService.Confirm($"Удалить показание по ресурсу «{target.Resource}»?"))
            {
                _dataService.Delete(target);
                OnPropertyChanged(nameof(TotalAmount));
            }
        }

        private bool CanEditOrDelete(MeterReading? item) => (item ?? SelectedReading) != null;

        partial void OnSelectedReadingChanged(MeterReading? value)
        {
            EditReadingCommand.NotifyCanExecuteChanged();
            DeleteReadingCommand.NotifyCanExecuteChanged();
        }
    }
}
