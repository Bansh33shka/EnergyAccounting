using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using EnergyAccounting.Models;
using EnergyAccounting.Services;

namespace EnergyAccounting.ViewModels
{
    public partial class ReadingEditViewModel : ObservableObject, IParameterReceiver
    {
        private readonly IDataService _dataService;
        private readonly INavigationService _navigationService;
        private MeterReading? _editingItem;

        public List<string> Resources { get; } = new() { "Вода", "Свет", "Газ" };

        [ObservableProperty] private string title = "Новое показание";
        [ObservableProperty] private string resource = "Вода";
        [ObservableProperty] private double previousReading;
        [ObservableProperty] private double currentReading;
        [ObservableProperty] private decimal tariff;

        public ReadingEditViewModel(IDataService dataService, INavigationService navigationService)
        {
            _dataService = dataService;
            _navigationService = navigationService;
        }

        public void ReceiveParameter(object? parameter)
        {
            if (parameter is MeterReading existing)
            {
                _editingItem = existing;
                Title = "Редактирование показания";
                Resource = existing.Resource;
                PreviousReading = existing.PreviousReading;
                CurrentReading = existing.CurrentReading;
                Tariff = existing.Tariff;
            }
            else
            {
                _editingItem = null;
                Title = "Добавление показания";
                Resource = "Вода";
                PreviousReading = 0;
                CurrentReading = 0;
                Tariff = 0;
            }
        }

        [RelayCommand(CanExecute = nameof(CanSave))]
        private void Save()
        {
            if (_editingItem == null)
            {
                var newItem = new MeterReading
                {
                    Resource = Resource,
                    PreviousReading = PreviousReading,
                    CurrentReading = CurrentReading,
                    Tariff = Tariff
                };
                _dataService.Add(newItem);
            }
            else
            {
                _editingItem.Resource = Resource;
                _editingItem.PreviousReading = PreviousReading;
                _editingItem.CurrentReading = CurrentReading;
                _editingItem.Tariff = Tariff;
                _dataService.Update(_editingItem);
            }

            _navigationService.GoBack();
        }

        private bool CanSave() => CurrentReading >= PreviousReading && Tariff > 0 && !string.IsNullOrWhiteSpace(Resource);

        partial void OnCurrentReadingChanged(double value) => SaveCommand.NotifyCanExecuteChanged();
        partial void OnPreviousReadingChanged(double value) => SaveCommand.NotifyCanExecuteChanged();
        partial void OnTariffChanged(decimal value) => SaveCommand.NotifyCanExecuteChanged();
        partial void OnResourceChanged(string value) => SaveCommand.NotifyCanExecuteChanged();

        [RelayCommand]
        private void Cancel() => _navigationService.GoBack();
    }
}
