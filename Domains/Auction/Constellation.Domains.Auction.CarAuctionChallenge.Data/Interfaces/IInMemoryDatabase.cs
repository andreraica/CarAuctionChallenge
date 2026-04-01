using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using AuctionEntity = Constellation.Domains.Auction.Domain.Entities.Auctions.Auction;

namespace Constellation.Domains.Auction.Data.Interfaces
{
    public interface IInMemoryDatabase
    {
        List<Vehicle> Vehicles { get; set; }
        List<AuctionEntity> Auctions { get; set; }
    }
}