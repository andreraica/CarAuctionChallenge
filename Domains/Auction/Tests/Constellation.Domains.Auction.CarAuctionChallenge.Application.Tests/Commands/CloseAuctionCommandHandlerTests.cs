using Constellation.Domains.Auction.Application.Commands.CloseAuction;
using Constellation.Domains.Auction.Data.Interfaces;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using Moq;
using AuctionEntity = Constellation.Domains.Auction.Domain.Entities.Auctions.Auction;

namespace Constellation.Domains.Auction.CarAuctionChallenge.Application.Tests.Commands
{
    public class CloseAuctionCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_CloseAuction_WhenAuctionExistsAndActive()
        {
            // Arrange
            var repository = new Mock<IAuctionRepository>();

            // create a vehicle to attach to the auction
            var vehicle = new Sedan("veh-1", "Toyota", "Corolla", 2020, 1000m, 4);
            var auction = new AuctionEntity("auc-1", vehicle);

            repository.Setup(r => r.GetByIdAsync("auc-1")).ReturnsAsync(auction);

            var handler = new CloseAuctionCommandHandler(repository.Object);

            var command = new CloseAuctionCommand { AuctionId = "auc-1" };

            // Act
            await handler.HandleAsync(command);

            // Assert
            Assert.False(auction.IsActive);
            Assert.Equal("auc-1", auction.Id);

            repository.Verify(r => r.UpdateAsync(It.IsAny<AuctionEntity>()), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_CloseAuction_ThrowsInvalidOperation_WhenAuctionNotFound()
        {
            // Arrange
            var repository = new Mock<IAuctionRepository>();

            var handler = new CloseAuctionCommandHandler(repository.Object);
            var command = new CloseAuctionCommand { AuctionId = "non-existent" };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command));
            repository.Verify(r => r.UpdateAsync(It.IsAny<AuctionEntity>()), Times.Never);

        }
    }
}