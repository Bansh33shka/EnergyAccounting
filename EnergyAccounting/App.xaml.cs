using System;
using System.Windows;
using EnergyAccounting.Services;
using EnergyAccounting.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace EnergyAccounting
{
    public partial class App : Application
    {
        public IServiceProvider Services { get; }

        public App()
        {
            var services = new ServiceCollection();

            // База данных и сервисы
            services.AddSingleton<AppDbContext>();
            services.AddSingleton<IDataService, DataService>();
            services.AddSingleton<IDialogService, WpfDialogService>();
            services.AddSingleton<INavigationService, NavigationService>();

            // ViewModels
            services.AddSingleton<ShellViewModel>();
            services.AddTransient<MainViewModel>();
            services.AddTransient<ReadingEditViewModel>();

            // Главное окно
            services.AddSingleton<MainWindow>();

            Services = services.BuildServiceProvider();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var nav = Services.GetRequiredService<INavigationService>();
            nav.NavigateTo<MainViewModel>();

            var mainWindow = Services.GetRequiredService<MainWindow>();
            mainWindow.DataContext = Services.GetRequiredService<ShellViewModel>();
            mainWindow.Show();
        }
    }
}
