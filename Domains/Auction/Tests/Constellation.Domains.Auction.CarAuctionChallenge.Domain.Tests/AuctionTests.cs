using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using AuctionEntity = Constellation.Domains.Auction.Domain.Entities.Auctions.Auction;

namespace Constellation.Domains.Auction.CarAuctionChallenge.Domain.Tests
{
    public class AuctionTests
    {
        private class TestVehicle : Vehicle
        {
            public TestVehicle(string id, string manufacturer, string model, int year, decimal startingBid)
                : base(id, manufacturer, model, year, startingBid) { }
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void NewAuction_InvalidId_Throws(string? id)
        {
            var vehicle = new TestVehicle("v1", "Make", "Model", 2000, 100m);
            Assert.Throws<ArgumentException>(() => new AuctionEntity(id!, vehicle));
        }

        [Fact]
        public void NewAuction_InvalidVehicle_Throws()
        {
            Assert.Throws<ArgumentException>(() => new AuctionEntity("a1", null));
        }

        [Fact]
        public void NewAuction_Valid_SetsStartingBidAndActive()
        {
            var vehicle = new TestVehicle("v1", "Make", "Model", 2000, 100m);
            var auction = new AuctionEntity("a1", vehicle);

            Assert.Equal("a1", auction.Id);
            Assert.Equal(100m, auction.CurrentHighestBid);
            Assert.True(auction.IsActive);
            Assert.Equal(vehicle, auction.Vehicle);
            Assert.Empty(auction.Bids);
            Assert.Null(auction.CurrentWinner);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void Auction_PlaceBid_InvalidBidder_ThrowsArgumentException(string? bidder)
        {
            var vehicle = new TestVehicle("v1", "Make", "Model", 2000, 100m);
            var auction = new AuctionEntity("a1", vehicle);

            Assert.Throws<ArgumentException>(() => auction.PlaceBid(bidder!, 150m));
        }

        [Theory]
        [InlineData(100.0)] // equal to starting bid
        [InlineData(50.0)]  // lower than starting bid
        public void Auction_PlaceBid_AmountNotHigherThanCurrentHighest_ThrowsInvalidOperationException(double amountDouble)
        {
            var amount = (decimal)amountDouble;
            var vehicle = new TestVehicle("v1", "Make", "Model", 2000, 100m);
            var auction = new AuctionEntity("a1", vehicle);

            Assert.Throws<InvalidOperationException>(() => auction.PlaceBid("Alice", amount));
        }

        [Fact]
        public void Auction_PlaceBid_Valid_RegistersBidAndUpdatesWinnerAndHighest()
        {
            var vehicle = new TestVehicle("v1", "Make", "Model", 2000, 100m);
            var auction = new AuctionEntity("a1", vehicle);

            auction.PlaceBid("Alice", 150m);

            Assert.Equal(150m, auction.CurrentHighestBid);
            Assert.Equal("Alice", auction.CurrentWinner);
            Assert.Single(auction.Bids);
            var bid = Assert.Single(auction.Bids);
            Assert.Equal("Alice", bid.BidderName);
            Assert.Equal(150m, bid.Amount);
        }

        [Fact]
        public void Auction_Close_Twice_ThrowsInvalidOperationException()
        {
            var vehicle = new TestVehicle("v1", "Make", "Model", 2000, 100m);
            var auction = new AuctionEntity("a1", vehicle);

            auction.Close();
            Assert.False(auction.IsActive);

            Assert.Throws<InvalidOperationException>(() => auction.Close());
        }

        [Fact]
        public void Auction_PlaceBid_OnClosedAuction_ThrowsInvalidOperationException()
        {
            var vehicle = new TestVehicle("v1", "Make", "Model", 2000, 100m);
            var auction = new AuctionEntity("a1", vehicle);

            auction.Close();

            Assert.Throws<InvalidOperationException>(() => auction.PlaceBid("Bob", 200m));
        }
    }
}