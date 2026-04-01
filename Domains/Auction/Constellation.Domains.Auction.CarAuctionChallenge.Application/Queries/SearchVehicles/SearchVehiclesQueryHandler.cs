using Constellation.Domains.Auction.Application.Mappings;
using Constellation.Domains.Auction.Application.Responses;
using Constellation.Domains.Auction.Data.Interfaces;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using Constellation.Domains.Auction.Domain.Enums;

namespace Constellation.Domains.Auction.Application.Queries.SearchVehicles
{
    public class SearchVehiclesQueryHandler : ISearchVehiclesQueryHandler
    {
        private readonly IVehicleRepository _repository;

        public SearchVehiclesQueryHandler(IVehicleRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<VehicleResponse>> HandleAsync(SearchVehiclesQuery query)
        {
            var vehicles = await _repository.GetAllAsync();

            if (!string.IsNullOrWhiteSpace(query.Manufacturer))
                vehicles = vehicles.Where(v =>
                    v.Manufacturer.Equals(query.Manufacturer, StringComparison.OrdinalIgnoreCase));

            if (!string.IsNullOrWhiteSpace(query.Model))
                vehicles = vehicles.Where(v =>
                    v.Model.Equals(query.Model, StringComparison.OrdinalIgnoreCase));

            if (query.Year.HasValue)
                vehicles = vehicles.Where(v => v.Year == query.Year.Value);

            if (query.Type.HasValue)
                vehicles = FilterByType(vehicles, query.Type.Value);

            return VehicleResponseMapper.ToResponse(vehicles);
        }

        private IEnumerable<Vehicle> FilterByType(IEnumerable<Vehicle> vehicles, VehicleType type)
        {
            return type switch
            {
                VehicleType.Sedan => vehicles.OfType<Sedan>(),
                VehicleType.SUV => vehicles.OfType<SUV>(),
                VehicleType.Truck => vehicles.OfType<Truck>(),
                VehicleType.Hatchback => vehicles.OfType<Hatchback>(),
                _ => vehicles
            };
        }
    }
}
