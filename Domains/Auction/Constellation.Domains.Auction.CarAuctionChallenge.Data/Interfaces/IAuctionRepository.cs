namespace Constellation.Domains.Auction.Data.Interfaces
{
    public interface IAuctionRepository
    {
        Task AddAsync(Domain.Entities.Auctions.Auction auction);
        Task<IEnumerable<Domain.Entities.Auctions.Auction>> GetAllAsync();
        Task<Domain.Entities.Auctions.Auction?> GetByIdAsync(string id);
        Task UpdateAsync(Domain.Entities.Auctions.Auction auction);
        Task<Domain.Entities.Auctions.Auction?> GetByVehicleIdAsync(string id);
    }
}