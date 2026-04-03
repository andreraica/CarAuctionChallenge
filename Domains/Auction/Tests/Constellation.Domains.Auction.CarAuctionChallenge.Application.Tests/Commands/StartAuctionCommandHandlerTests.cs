using Constellation.Domains.Auction.Application.Commands.StartAuction;
using Constellation.Domains.Auction.Data.Interfaces;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using Moq;
using AuctionEntity = Constellation.Domains.Auction.Domain.Entities.Auctions.Auction;

namespace Constellation.Domains.Auction.CarAuctionChallenge.Application.Tests.Commands
{
    public class StartAuctionCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_CreatesStartingAuction_WhenValid()
        {
            // Arrange
            var auctionRepo = new Mock<IAuctionRepository>();
            var vehicleRepo = new Mock<IVehicleRepository>();

            var vehicle = new Sedan("veh-1", "Toyota", "Corolla", 2020, 1000m, 4);

            vehicleRepo.Setup(r => r.GetByIdAsync("veh-1")).ReturnsAsync(vehicle);

            var handler = new StartAuctionCommandHandler(auctionRepo.Object, vehicleRepo.Object);

            var command = new StartAuctionCommand
            {
                AuctionId = "auc-1",
                VehicleId = "veh-1"
            };

            // Act
            var result = await handler.HandleAsync(command);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("auc-1", result.Id);
            Assert.Equal("veh-1", result.Vehicle.Id);
            Assert.True(result.IsActive);

            auctionRepo.Verify(r => r.AddAsync(It.IsAny<AuctionEntity>()), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_CreatesStartingAuction_ThrowsInvalidOperation_WhenAuctionAlreadyExistsActive()
        {
            // Arrange
            var auctionRepo = new Mock<IAuctionRepository>();
            var vehicleRepo = new Mock<IVehicleRepository>();

            var vehicle = new Sedan("veh-2", "Honda", "Civic", 2019, 500m, 4);
            
            // pre-existing active auction
            var existing = new AuctionEntity("auc-2", vehicle);

            auctionRepo.Setup(r => r.GetByIdAsync("auc-2")).ReturnsAsync(existing);

            var handler = new StartAuctionCommandHandler(auctionRepo.Object, vehicleRepo.Object);

            var command = new StartAuctionCommand
            {
                AuctionId = "auc-2",
                VehicleId = "veh-2"
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command));

            auctionRepo.Verify(r => r.AddAsync(It.IsAny<AuctionEntity>()), Times.Never);
            Assert.Equal("It is not possible start an ongoing Auction", ex.Message);
        }

        [Fact]
        public async Task HandleAsync_CreatesStartingAuction_ThrowsInvalidOperation_WhenVehicleDoesNotExist()
        {
            // Arrange
            var auctionRepo = new Mock<IAuctionRepository>();
            var vehicleRepo = new Mock<IVehicleRepository>(); 

            var handler = new StartAuctionCommandHandler(auctionRepo.Object, vehicleRepo.Object);

            var command = new StartAuctionCommand
            {
                AuctionId = "auc-3",
                VehicleId = "non-existent-veh"
            };

            // Act & Assert
            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command));

            auctionRepo.Verify(r => r.AddAsync(It.IsAny<AuctionEntity>()), Times.Never);
            Assert.Equal("Vehicle does not exist", ex.Message);
        }
    }
}