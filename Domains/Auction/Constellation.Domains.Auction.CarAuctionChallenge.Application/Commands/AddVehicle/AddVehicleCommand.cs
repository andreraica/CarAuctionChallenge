using Constellation.Domains.Auction.Domain.Enums;

namespace Constellation.Domains.Auction.Application.Commands.AddVehicle
{
    public class AddVehicleCommand
    {
        public string Id { get; set; } = default!;
        public string Manufacturer { get; set; } = default!;
        public string Model { get; set; } = default!;
        public int Year { get; set; }
        public decimal StartingBid { get; set; }

        public EVehicleType Type { get; set; }

        // específicos
        public int? NumberOfDoors { get; set; }
        public int? NumberOfSeats { get; set; }
        public decimal? LoadCapacity { get; set; }
    }
}
