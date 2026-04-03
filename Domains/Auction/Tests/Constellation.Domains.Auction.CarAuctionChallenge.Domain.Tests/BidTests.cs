using Constellation.Domains.Auction.Domain.Entities.Auctions;

namespace Constellation.Domains.Auction.CarAuctionChallenge.Domain.Tests
{
    public class BidTests
    {
        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void Bid_InvalidBidder_Throws(string? bidder)
        {
            Assert.Throws<ArgumentException>(() => new Bid(bidder!, 10m));
        }

        [Theory]
        [InlineData(0.0)]
        [InlineData(-1.0)]
        public void Bid_NonPositiveAmount_Throws(double amountDouble)
        {
            var amount = (decimal)amountDouble;
            Assert.Throws<ArgumentException>(() => new Bid("Alice", amount));
        }

        [Theory]
        [InlineData("")]
        [InlineData(" ")]
        public void Bid_NonEmptyBidder_Throws(string bidder)
        {
            Assert.Throws<ArgumentException>(() => new Bid(bidder, 10));
        }

        [Fact]
        public void Bid_Valid_SetsProperties()
        {
            var before = DateTime.UtcNow;
            var bid = new Bid("Alice", 25m);
            var after = DateTime.UtcNow;

            Assert.Equal("Alice", bid.BidderName);
            Assert.Equal(25m, bid.Amount);
            Assert.True(bid.CreatedAt >= before && bid.CreatedAt <= after);
            Assert.Equal(DateTimeKind.Utc, bid.CreatedAt.Kind);
        }
    }
}