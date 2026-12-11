using CommunityToolkit.Mvvm.ComponentModel;

namespace EnergyAccounting.Models
{
    public partial class MeterReading : ObservableObject
    {
        public int Id { get; set; }

        [ObservableProperty]
        private string resource = "Вода";

        [ObservableProperty]
        private double previousReading;

        [ObservableProperty]
        private double currentReading;

        [ObservableProperty]
        private decimal tariff;

        public double Consumption => CurrentReading - PreviousReading;
        public decimal Amount => (decimal)Consumption * Tariff;

        partial void OnCurrentReadingChanged(double value)
        {
            OnPropertyChanged(nameof(Consumption));
            OnPropertyChanged(nameof(Amount));
        }

        partial void OnPreviousReadingChanged(double value)
        {
            OnPropertyChanged(nameof(Consumption));
            OnPropertyChanged(nameof(Amount));
        }

        partial void OnTariffChanged(decimal value)
        {
            OnPropertyChanged(nameof(Amount));
        }
    }
}
