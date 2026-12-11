using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace EnergyAccounting.Services
{
    public interface IDialogService
    {
        bool Confirm(string message, string title = "Подтверждение");
        void ShowInfo(string message, string title = "Информация");
    }
}
