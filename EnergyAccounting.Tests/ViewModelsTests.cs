using System.Collections.ObjectModel;
using EnergyAccounting.Models;
using EnergyAccounting.Services;
using EnergyAccounting.ViewModels;
using Moq;
using Xunit;

namespace EnergyAccounting.Tests
{
    public class ViewModelsTests
    {
        [Theory]
        [InlineData(100, 90, 50, false)]
        [InlineData(100, 100, 0, false)]
        [InlineData(100, 100, -5, false)]
        [InlineData(100, 120, 45.5, true)]
        public void ReadingEditViewModel_SaveCanExecute_ValidatesBoundaryValues(
            double prev, double curr, decimal tariff, bool expectedCanExecute)
        {
            // Arrange
            var mockData = new Mock<IDataService>();
            var mockNav = new Mock<INavigationService>();
            var vm = new ReadingEditViewModel(mockData.Object, mockNav.Object)
            {
                Resource = "Вода",
                PreviousReading = prev,
                CurrentReading = curr,
                Tariff = tariff
            };

            // Act
            var canExecute = vm.SaveCommand.CanExecute(null);

            // Assert
            Assert.Equal(expectedCanExecute, canExecute);
        }

        [Fact]
        public void ReadingEditViewModel_SaveCommand_AddsItemAndNavigatesBack()
        {
            // Arrange
            var mockData = new Mock<IDataService>();
            var mockNav = new Mock<INavigationService>();
            var vm = new ReadingEditViewModel(mockData.Object, mockNav.Object);
            vm.ReceiveParameter(null);
            vm.Resource = "Свет";
            vm.PreviousReading = 100;
            vm.CurrentReading = 150;
            vm.Tariff = 6.0m;

            // Act
            vm.SaveCommand.Execute(null);

            // Assert
            mockData.Verify(d => d.Add(It.Is<MeterReading>(r =>
                r.Resource == "Свет" && r.Consumption == 50 && r.Amount == 300m)), Times.Once);
            mockNav.Verify(n => n.GoBack(), Times.Once);
        }

        [Fact]
        public void MainViewModel_DeleteReading_WhenUserCancelsDialog_DoesNotDelete()
        {
            // Arrange
            var item = new MeterReading { Resource = "Газ", PreviousReading = 10, CurrentReading = 20, Tariff = 5m };
            var mockData = new Mock<IDataService>();
            mockData.Setup(d => d.Readings).Returns(new ObservableCollection<MeterReading> { item });

            var mockNav = new Mock<INavigationService>();
            var mockDialog = new Mock<IDialogService>();
            mockDialog.Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>())).Returns(false);

            var vm = new MainViewModel(mockData.Object, mockNav.Object, mockDialog.Object);

            // Act
            vm.DeleteReadingCommand.Execute(item);

            // Assert
            mockData.Verify(d => d.Delete(It.IsAny<MeterReading>()), Times.Never);
        }

        [Fact]
        public void MainViewModel_DeleteReading_WhenUserConfirmsDialog_DeletesItem()
        {
            // Arrange
            var item = new MeterReading { Resource = "Газ", PreviousReading = 10, CurrentReading = 20, Tariff = 5m };
            var mockData = new Mock<IDataService>();
            mockData.Setup(d => d.Readings).Returns(new ObservableCollection<MeterReading> { item });

            var mockNav = new Mock<INavigationService>();
            var mockDialog = new Mock<IDialogService>();
            mockDialog.Setup(d => d.Confirm(It.IsAny<string>(), It.IsAny<string>())).Returns(true);

            var vm = new MainViewModel(mockData.Object, mockNav.Object, mockDialog.Object);

            // Act
            vm.DeleteReadingCommand.Execute(item);

            // Assert
            mockData.Verify(d => d.Delete(item), Times.Once);
        }
    }
}
