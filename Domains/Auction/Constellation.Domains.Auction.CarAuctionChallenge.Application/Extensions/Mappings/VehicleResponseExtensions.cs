using Constellation.Domains.Auction.Application.Responses;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using Constellation.Domains.Auction.Domain.Enums;

namespace Constellation.Domains.Auction.Application.Extensions.Mappings
{
    public static class VehicleResponseExtensions
    {
        public static VehicleResponse ToResponse(this Vehicle vehicle)
        {
            return new VehicleResponse
            {
                Id = vehicle.Id,
                Manufacturer = vehicle.Manufacturer,
                Model = vehicle.Model,
                Year = vehicle.Year,
                Type = MapType(vehicle)
            };
        }

        public static IEnumerable<VehicleResponse> ToResponse(this IEnumerable<Vehicle> vehicles)
        {
            return vehicles.Select(v => v.ToResponse());
        }

        private static EVehicleType MapType(Vehicle vehicle)
        {
            return vehicle switch
            {
                Sedan => EVehicleType.Sedan,
                SUV => EVehicleType.SUV,
                Truck => EVehicleType.Truck,
                Hatchback => EVehicleType.Hatchback,
                _ => throw new ArgumentException("Unknown vehicle type")
            };
        }
    }
}
