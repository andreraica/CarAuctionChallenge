using Constellation.Domains.Auction.Application.Commands.AddVehicle;
using Constellation.Domains.Auction.Data.Interfaces;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using Constellation.Domains.Auction.Domain.Enums;
using Moq;

namespace Constellation.Domains.Auction.CarAuctionChallenge.Application.Tests.Commands
{
    public class AddVehicleCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_AddsVehicle_WhenIdDoesNotExist()
        {
            // Arrange
            var repository = new Mock<IVehicleRepository>();

            var handler = new AddVehicleCommandHandler(repository.Object);

            var command = new AddVehicleCommand
            {
                Id = "SED1",
                Manufacturer = "Toyota",
                Model = "Corolla",
                Year = 2020,
                StartingBid = 1000,
                Type = EVehicleType.Sedan,
                NumberOfDoors = 4
            };

            // Act
            var result = await handler.HandleAsync(command);

            // Assert
            Assert.NotNull(result);
            Assert.IsType<Sedan>(result);
            Assert.Equal("SED1", result.Id);
            Assert.Equal("Toyota", result.Manufacturer);
            Assert.Equal("Corolla", result.Model);
            Assert.Equal(2020, result.Year);
            Assert.Equal(1000, result.StartingBid);
            Assert.Equal(4, ((Sedan)result).NumberOfDoors);

            repository.Verify(r => r.AddAsync(It.IsAny<Vehicle>()), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_AddsVehicle_ThrowsInvalidOperation_WhenIdAlreadyExists()
        {
            // Arrange
            var repository = new Mock<IVehicleRepository>();

            repository.Setup(r => r.GetByIdAsync("SED1")).ReturnsAsync(new Sedan("SED1", "Toyota", "Corolla", 2020, 1000m, 4));

            var handler = new AddVehicleCommandHandler(repository.Object);

            var command = new AddVehicleCommand
            {
                Id = "SED1",
                Manufacturer = "Toyota",
                Model = "Corolla",
                Year = 2020,
                StartingBid = 1000m,
                Type = EVehicleType.Sedan,
                NumberOfDoors = 4
            };

            // Act & Assert
            repository.Verify(r => r.AddAsync(It.IsAny<Vehicle>()), Times.Never);
            
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command));
            repository.Verify(r => r.AddAsync(It.IsAny<Vehicle>()), Times.Never);
        }
    }
}