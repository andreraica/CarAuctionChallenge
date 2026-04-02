using AuctionEntity = Constellation.Domains.Auction.Domain.Entities.Auctions.Auction;

namespace Constellation.Domains.Auction.Data.Interfaces
{
    public interface IAuctionRepository
    {
        Task AddAsync(AuctionEntity auction);
        Task<IEnumerable<AuctionEntity>> GetAllAsync();
        Task<AuctionEntity?> GetByIdAsync(string id);
        Task UpdateAsync(AuctionEntity auction);
        Task<AuctionEntity?> GetByVehicleIdAsync(string id);
    }
}