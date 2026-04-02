using Constellation.Domains.Auction.Application.Extensions.Mappings;
using Constellation.Domains.Auction.Application.Responses;
using Constellation.Domains.Auction.Data.Interfaces;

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
            var vehicles = await _repository.SearchAsync(query.Manufacturer, query.Model, query.Year, query.Type);

            return vehicles.ToResponse();
        }
    }
}
