using Constellation.Domains.Auction.Data.Interfaces;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;

namespace Constellation.Domains.Auction.Application.Queries.SearchVehicles
{
    public class SearchVehiclesQueryHandler : ISearchVehiclesQueryHandler
    {
        private readonly IVehicleRepository _repository;

        public SearchVehiclesQueryHandler(IVehicleRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Vehicle>> HandleAsync(SearchVehiclesQuery query)
        {
            var vehicles = await _repository.SearchAsync(query.Manufacturer, query.Model, query.Year, query.Type);

            return vehicles;
        }
    }
}
