using EnergyAccounting.Models;
using Xunit;

namespace EnergyAccounting.Tests
{
    public class MeterReadingTests
    {
        [Fact]
        public void ConsumptionAndAmount_WhenReadingsAreZero_ReturnsZero()
        {
            // Arrange
            var reading = new MeterReading
            {
                PreviousReading = 0,
                CurrentReading = 0,
                Tariff = 45.5m
            };

            // Act & Assert
            Assert.Equal(0, reading.Consumption);
            Assert.Equal(0m, reading.Amount);
        }

        [Theory]
        [InlineData(100, 120, 45.5, 20, 910.0)]
        [InlineData(500, 500, 6.2, 0, 0.0)]
        [InlineData(200, 190, 7.1, -10, -71.0)]
        public void ConsumptionAndAmount_BoundaryValues_CalculatesCorrectly(
            double prev, double curr, decimal tariff, double expectedCons, decimal expectedAmount)
        {
            // Arrange
            var reading = new MeterReading
            {
                PreviousReading = prev,
                CurrentReading = curr,
                Tariff = tariff
            };

            // Act & Assert
            Assert.Equal(expectedCons, reading.Consumption);
            Assert.Equal(expectedAmount, reading.Amount);
        }
    }
}
