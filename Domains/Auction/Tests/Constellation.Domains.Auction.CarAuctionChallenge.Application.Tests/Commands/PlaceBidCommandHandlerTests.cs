using Constellation.Domains.Auction.Application.Commands.PlaceBid;
using Constellation.Domains.Auction.Data.Interfaces;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using Moq;
using AuctionEntity = Constellation.Domains.Auction.Domain.Entities.Auctions.Auction;

namespace Constellation.Domains.Auction.CarAuctionChallenge.Application.Tests.Commands
{
    public class PlaceBidCommandHandlerTests
    {
        [Fact]
        public async Task HandleAsync_PlacesBid_WhenAuctionExistsAndBidIsHigher()
        {
            // Arrange
            var repository = new Mock<IAuctionRepository>();

            var vehicle = new Sedan("veh-1", "Toyota", "Corolla", 2020, 1000m, 4);
            var auction = new AuctionEntity("auc-1", vehicle);

            repository.Setup(r => r.GetByIdAsync("auc-1")).ReturnsAsync(auction);

            var handler = new PlaceBidCommandHandler(repository.Object);

            var command = new PlaceBidCommand
            {
                AuctionId = "auc-1",
                Bidder = "Alice",
                Amount = 1200m
            };

            // Act
            await handler.HandleAsync(command);

            // Assert
            Assert.Equal(1200m, auction.CurrentHighestBid);
            Assert.Equal("Alice", auction.CurrentWinner);
            repository.Verify(r => r.UpdateAsync(It.IsAny<AuctionEntity>()), Times.Once);
        }

        [Fact]
        public async Task HandleAsync_PlacesBid_ThrowsInvalidOperation_WhenAuctionNotFound()
        {
            // Arrange
            var repository = new Mock<IAuctionRepository>();

            var handler = new PlaceBidCommandHandler(repository.Object);

            var command = new PlaceBidCommand
            {
                AuctionId = "non-existent",
                Bidder = "Bob",
                Amount = 1500m
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command));
            repository.Verify(r => r.UpdateAsync(It.IsAny<AuctionEntity>()), Times.Never);
        }

        [Theory]
        [InlineData(-10)]
        [InlineData(500)]
        [InlineData(1000)]
        public async Task HandleAsync_PlacesBid_ThrowsInvalidOperation_WhenBidIsNotHigherThanCurrent(decimal bidAmount)
        {
            // Arrange
            var repository = new Mock<IAuctionRepository>();

            var vehicle = new Sedan("veh-2", "Honda", "Civic", 2019, 1000, 4);
            var auction = new AuctionEntity("auc-2", vehicle);

            repository.Setup(r => r.GetByIdAsync("auc-2")).ReturnsAsync(auction);

            var handler = new PlaceBidCommandHandler(repository.Object);

            var command = new PlaceBidCommand
            {
                AuctionId = "auc-2",
                Bidder = "Charlie",
                Amount = bidAmount
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => handler.HandleAsync(command));
            repository.Verify(r => r.UpdateAsync(It.IsAny<AuctionEntity>()), Times.Never);
        }
    }
}