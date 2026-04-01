using Constellation.Domains.Auction.Data.Interfaces;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using AuctionEntity = Constellation.Domains.Auction.Domain.Entities.Auctions.Auction;

namespace Constellation.Domains.Auction.Data
{
    public class InMemoryDatabase : IInMemoryDatabase
    {
        public List<Vehicle> Vehicles { get; set; } = new();
        public List<AuctionEntity> Auctions { get; set; } = new();
    }
}
