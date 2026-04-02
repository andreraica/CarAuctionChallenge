using Constellation.Domains.Auction.Domain.Enums;

namespace Constellation.Domains.Auction.Application.Responses
{
    public class VehicleResponse
    {
        public string Id { get; set; } = default!;
        public string? Manufacturer { get; set; }
        public string? Model { get; set; }
        public int? Year { get; set; }
        public EVehicleType? Type { get; set; }
    }
}
