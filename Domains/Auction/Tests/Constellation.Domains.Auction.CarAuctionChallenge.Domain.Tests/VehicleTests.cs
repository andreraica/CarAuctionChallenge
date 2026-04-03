using Constellation.Domains.Auction.Domain.Entities.Vehicles;

namespace Constellation.Domains.Auction.CarAuctionChallenge.Domain.Tests
{
    public class VehicleTests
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
        public void Vehicle_InvalidId_Throws(string? id)
        {
            Assert.Throws<ArgumentException>(() => new TestVehicle(id!, "Make", "Model", 2000, 0m));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void Vehicle_InvalidManufacturer_Throws(string? manufacturer)
        {
            Assert.Throws<ArgumentException>(() => new TestVehicle("v1", manufacturer!, "Model", 2000, 0m));
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData(" ")]
        public void Vehicle_InvalidModel_Throws(string? model)
        {
            Assert.Throws<ArgumentException>(() => new TestVehicle("v1", "Make", model!, 2000, 0m));
        }

        [Theory]
        [InlineData(1885)]
        [InlineData(-1)]
        public void Ctor_InvalidYear_Throws(int year)
        {
            Assert.Throws<ArgumentException>(() => new TestVehicle("v1", "Make", "Model", year, 0m));
        }

        [Theory]
        [InlineData(-0.01)]
        [InlineData(-100.0)]
        public void Vehicle_NegativeStartingBid_Throws(double startingBidDouble)
        {
            var startingBid = (decimal)startingBidDouble;
            Assert.Throws<ArgumentException>(() => new TestVehicle("v1", "Make", "Model", 2000, startingBid));
        }

        [Fact]
        public void Vehicle_Valid_SetsProperties()
        {
            var vehicle = new TestVehicle("v1", "Make", "Model", 2000, 100m);

            Assert.Equal("v1", vehicle.Id);
            Assert.Equal("Make", vehicle.Manufacturer);
            Assert.Equal("Model", vehicle.Model);
            Assert.Equal(2000, vehicle.Year);
            Assert.Equal(100m, vehicle.StartingBid);
        }
    }
}