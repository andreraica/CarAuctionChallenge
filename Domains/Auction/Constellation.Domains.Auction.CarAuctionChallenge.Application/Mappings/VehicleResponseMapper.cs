using Constellation.Domains.Auction.Application.Responses;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using Constellation.Domains.Auction.Domain.Enums;

namespace Constellation.Domains.Auction.Application.Mappings
{
    public static class VehicleResponseMapper
    {
        public static VehicleResponse ToResponse(Vehicle vehicle)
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

        public static IEnumerable<VehicleResponse> ToResponse(IEnumerable<Vehicle> vehicles)
        {
            return vehicles.Select(ToResponse);
        }

        private static VehicleType MapType(Vehicle vehicle)
        {
            return vehicle switch
            {
                Sedan => VehicleType.Sedan,
                SUV => VehicleType.SUV,
                Truck => VehicleType.Truck,
                Hatchback => VehicleType.Hatchback,
                _ => throw new ArgumentException("Unknown vehicle type")
            };
        }
    }
}
