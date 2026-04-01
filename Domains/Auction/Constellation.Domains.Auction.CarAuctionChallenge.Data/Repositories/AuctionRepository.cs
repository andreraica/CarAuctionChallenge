using Constellation.Domains.Auction.Data.Interfaces;
using AuctionEntity = Constellation.Domains.Auction.Domain.Entities.Auctions.Auction;

namespace Constellation.Domains.Auction.Data.Repositories
{
    public class AuctionRepository : IAuctionRepository
    {

        protected readonly IInMemoryDatabase _inMemoryDatabase;

        public AuctionRepository(IInMemoryDatabase inMemoryDatabase)
        {
            _inMemoryDatabase = inMemoryDatabase;
        }

        public Task<IEnumerable<AuctionEntity>> GetAllAsync()
        {
            return Task.FromResult(_inMemoryDatabase.Auctions.AsEnumerable());
        }

        public async Task<AuctionEntity?> GetByIdAsync(string id)
        {
            var result = await this.GetAllAsync();
            return result.SingleOrDefault(x => x.Id == id);
        }

        public async Task<AuctionEntity?> GetByVehicleIdAsync(string id)
        {
            var result = await this.GetAllAsync();
            return result.SingleOrDefault(x => x.VehicleId == id);
        }

        public Task AddAsync(AuctionEntity auction)
        {
            _inMemoryDatabase.Auctions.Add(auction);
            return Task.CompletedTask;
        }

        public async Task UpdateAsync(AuctionEntity auction)
        {
            var auctionResult = await GetByIdAsync(auction.Id);

            auctionResult = auction;
        }
    }
}
