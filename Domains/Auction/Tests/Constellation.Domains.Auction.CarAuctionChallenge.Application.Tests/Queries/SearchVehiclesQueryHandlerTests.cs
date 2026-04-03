using Constellation.Domains.Auction.Application.Queries.SearchVehicles;
using Constellation.Domains.Auction.Data.Interfaces;
using Constellation.Domains.Auction.Data.Repositories;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using Constellation.Domains.Auction.Domain.Enums;
using Moq;

namespace Constellation.Domains.Auction.CarAuctionChallenge.Application.Tests.Queries
{
    public class SearchVehiclesQueryHandlerTests
    {
        private readonly Mock<IInMemoryDatabase> _inMemoryDatabase;

        public SearchVehiclesQueryHandlerTests()
        {
            _inMemoryDatabase = new Mock<IInMemoryDatabase>();
            _inMemoryDatabase.Setup(db => db.Vehicles).Returns(
            [
                new Sedan("s-1", "Toyota", "Corolla", 2020, 1000m, 4),
                new SUV("suv-1", "Ford", "Explorer", 2019, 2000m, 7),
                new Truck("t-1", "Volvo", "FH", 2021, 5000m, 1200m),
                new Truck("t-2", "Toyota", "Hilux", 2022, 3000m, 800m)
            ]);
        }

        [Fact]
        public async Task HandleAsync_ReturnsAll_WhenNoFiltersProvided()
        {
            // Arrange
            var repository = new VehicleRepository(_inMemoryDatabase.Object);

            var handler = new SearchVehiclesQueryHandler(repository);
            var query = new SearchVehiclesQuery(); 

            // Act
            var result = (await handler.HandleAsync(query)).ToList();

            // Assert
            Assert.Equal(4, result.Count);
        }

        [Fact]
        public async Task HandleAsync_FiltersByManufacturerAndModel()
        {
            // Arrange
            var repository = new VehicleRepository(_inMemoryDatabase.Object);

            var handler = new SearchVehiclesQueryHandler(repository);
            var query = new SearchVehiclesQuery { Manufacturer = "Toyota", Model = "Corolla" };

            // Act
            var result = (await handler.HandleAsync(query)).ToList();

            // Assert
            Assert.Single(result);
            Assert.IsType<Sedan>(result.First());
            Assert.Equal("Corolla", result.First().Model);
        }

        [Fact]
        public async Task HandleAsync_FiltersByType()
        {
            // Arrange
            var repository = new VehicleRepository(_inMemoryDatabase.Object);

            var handler = new SearchVehiclesQueryHandler(repository);
            var query = new SearchVehiclesQuery { Type = EVehicleType.Truck };

            // Act
            var result = (await handler.HandleAsync(query)).ToList();

            // Assert
            Assert.Equal(2, result.Count);
            Assert.All(result, v => Assert.IsType<Truck>(v));
        }
    }
}