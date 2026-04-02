using Constellation.Domains.Auction.Domain.Entities.Vehicles;

namespace Constellation.Domains.Auction.Application.Queries.SearchVehicles
{
    public interface ISearchVehiclesQueryHandler
    {
        Task<IEnumerable<Vehicle>> HandleAsync(SearchVehiclesQuery query);
    }
}