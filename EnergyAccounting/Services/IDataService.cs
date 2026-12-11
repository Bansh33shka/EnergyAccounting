using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using EnergyAccounting.Models;

namespace EnergyAccounting.Services
{
    public interface IDataService
    {
        ObservableCollection<MeterReading> Readings { get; }
        void Add(MeterReading item);
        void Update(MeterReading item);
        void Delete(MeterReading item);
    }
}
