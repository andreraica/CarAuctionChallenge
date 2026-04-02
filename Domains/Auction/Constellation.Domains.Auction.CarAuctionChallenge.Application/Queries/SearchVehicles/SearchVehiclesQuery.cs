using Constellation.Domains.Auction.Domain.Enums;

namespace Constellation.Domains.Auction.Application.Queries.SearchVehicles
{
    public class SearchVehiclesQuery
    {
        public string? Manufacturer { get; set; }
        public string? Model { get; set; }
        public int? Year { get; set; }
        public EVehicleType? Type { get; set; }
    }
}
