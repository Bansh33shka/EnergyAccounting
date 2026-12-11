using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;

namespace EnergyAccounting.Services
{
    public interface IParameterReceiver
    {
        void ReceiveParameter(object? parameter);
    }

    public class NavigationService : ObservableObject, INavigationService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly Stack<ObservableObject> _history = new();
        private ObservableObject? _currentViewModel;

        public ObservableObject? CurrentViewModel
        {
            get => _currentViewModel;
            private set => SetProperty(ref _currentViewModel, value);
        }

        public bool CanGoBack => _history.Count > 0;

        public NavigationService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public void NavigateTo<TViewModel>(object? parameter = null) where TViewModel : ObservableObject
        {
            if (CurrentViewModel != null)
            {
                _history.Push(CurrentViewModel);
                OnPropertyChanged(nameof(CanGoBack));
            }

            var vm = _serviceProvider.GetRequiredService<TViewModel>();
            if (vm is IParameterReceiver receiver)
            {
                receiver.ReceiveParameter(parameter);
            }

            CurrentViewModel = vm;
        }

        public void GoBack()
        {
            if (_history.Count > 0)
            {
                CurrentViewModel = _history.Pop();
                OnPropertyChanged(nameof(CanGoBack));
            }
        }
    }
}
