using System.Collections.ObjectModel;
using System.Linq;
using EnergyAccounting.Models;

namespace EnergyAccounting.Services
{
    public class DataService : IDataService
    {
        private readonly AppDbContext _context;

        public ObservableCollection<MeterReading> Readings { get; }

        public DataService(AppDbContext context)
        {
            _context = context;

            if (!_context.Readings.Any())
            {
                _context.Readings.AddRange(
                    new MeterReading { Resource = "Вода", PreviousReading = 100, CurrentReading = 120, Tariff = 45.5m },
                    new MeterReading { Resource = "Свет", PreviousReading = 500, CurrentReading = 650, Tariff = 6.2m },
                    new MeterReading { Resource = "Газ", PreviousReading = 200, CurrentReading = 215, Tariff = 7.1m }
                );
                _context.SaveChanges();
            }

            Readings = new ObservableCollection<MeterReading>(_context.Readings.ToList());
        }

        public void Add(MeterReading item)
        {
            _context.Readings.Add(item);
            _context.SaveChanges();
            Readings.Add(item);
        }

        public void Update(MeterReading item)
        {
            _context.Readings.Update(item);
            _context.SaveChanges();
        }

        public void Delete(MeterReading item)
        {
            _context.Readings.Remove(item);
            _context.SaveChanges();
            Readings.Remove(item);
        }
    }
}
