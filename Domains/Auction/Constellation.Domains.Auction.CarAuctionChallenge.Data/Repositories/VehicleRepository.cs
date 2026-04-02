using Constellation.Domains.Auction.Data.Interfaces;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using Constellation.Domains.Auction.Domain.Enums;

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

        public async Task<IEnumerable<Vehicle>> SearchAsync(string? manufacturer = null, string? model = null, int? year = null, EVehicleType? type = null)
        {
            var queryable = _inMemoryDatabase.Vehicles.AsQueryable();

            if (!string.IsNullOrWhiteSpace(manufacturer))
                queryable = queryable.Where(v => v.Manufacturer == manufacturer);

            if (!string.IsNullOrWhiteSpace(model))
                queryable = queryable.Where(v => v.Model == model);

            if (year.HasValue)
                queryable = queryable.Where(v => v.Year == year.Value);

            if (type.HasValue)
                queryable = FilterByType(queryable, type.Value);

            return queryable.ToList();
        }

        private IQueryable<Vehicle> FilterByType(IQueryable<Vehicle> vehicles, EVehicleType type)
        {
            return type switch
            {
                EVehicleType.Sedan => vehicles.OfType<Sedan>(),
                EVehicleType.SUV => vehicles.OfType<SUV>(),
                EVehicleType.Truck => vehicles.OfType<Truck>(),
                EVehicleType.Hatchback => vehicles.OfType<Hatchback>(),
                _ => vehicles
            };
        }
    }
}
