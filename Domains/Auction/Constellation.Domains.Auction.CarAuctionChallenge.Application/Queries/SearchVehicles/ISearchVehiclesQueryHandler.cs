using Constellation.Domains.Auction.Application.Responses;

namespace Constellation.Domains.Auction.Application.Queries.SearchVehicles
{
    public interface ISearchVehiclesQueryHandler
    {
        Task<IEnumerable<VehicleResponse>> HandleAsync(SearchVehiclesQuery query);
    }
}