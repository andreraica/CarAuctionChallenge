using Constellation.Domains.Auction.Data.Interfaces;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;

namespace Constellation.Domains.Auction.Data.Repositories
{
    public class VehicleRepository : IVehicleRepository
    {

        protected readonly IInMemoryDatabase _inMemoryDatabase;

        public VehicleRepository(IInMemoryDatabase inMemoryDatabase)
        {
            _inMemoryDatabase = inMemoryDatabase;
        }

        public Task<IEnumerable<Vehicle>> GetAllAsync()
        {
            return Task.FromResult(_inMemoryDatabase.Vehicles.AsEnumerable());
        }

        public async Task<Vehicle?> GetByIdAsync(string id)
        {
            var result = await this.GetAllAsync();
            return result.SingleOrDefault(x => x.Id == id);
        }

        public Task AddAsync(Vehicle vehicle)
        {
            _inMemoryDatabase.Vehicles.Add(vehicle);
            return Task.CompletedTask;
        }
    }
}
