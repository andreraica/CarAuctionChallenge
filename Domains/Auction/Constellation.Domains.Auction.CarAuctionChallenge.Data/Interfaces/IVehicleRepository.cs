using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using Constellation.Domains.Auction.Domain.Enums;

namespace Constellation.Domains.Auction.Data.Interfaces
{
    public interface IVehicleRepository
    {
        Task AddAsync(Vehicle vehicle);
        Task<IEnumerable<Vehicle>> GetAllAsync();
        Task<Vehicle?> GetByIdAsync(string id);
        Task<IEnumerable<Vehicle>> SearchAsync(string? manufacturer = null, string? model = null, int? year = null, EVehicleType? type = null);
    }
}