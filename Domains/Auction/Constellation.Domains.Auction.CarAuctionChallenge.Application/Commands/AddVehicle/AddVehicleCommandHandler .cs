using Constellation.Domains.Auction.Data.Interfaces;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using Constellation.Domains.Auction.Domain.Enums;

namespace Constellation.Domains.Auction.Application.Commands.AddVehicle
{
    public class AddVehicleCommandHandler : IAddVehicleCommandHandler
    {
        private readonly IVehicleRepository _repository;

        public AddVehicleCommandHandler(IVehicleRepository repository)
        {
            _repository = repository;
        }

        public async Task HandleAsync(AddVehicleCommand command)
        {
            // valida duplicidade
            var existing = await _repository.GetByIdAsync(command.Id);
            if (existing != null)
                throw new InvalidOperationException("Vehicle with same id already exists");

            var vehicle = AddVehicle(command);

            await _repository.AddAsync(vehicle);
        }

        private Vehicle AddVehicle(AddVehicleCommand cmd)
        {
            return cmd.Type switch
            {
                VehicleType.Sedan => new Sedan(
                    cmd.Id,
                    cmd.Manufacturer,
                    cmd.Model,
                    cmd.Year,
                    cmd.StartingBid,
                    cmd.NumberOfDoors ?? throw new ArgumentException("NumberOfDoors required")
                ),

                VehicleType.SUV => new SUV(
                    cmd.Id,
                    cmd.Manufacturer,
                    cmd.Model,
                    cmd.Year,
                    cmd.StartingBid,
                    cmd.NumberOfSeats ?? throw new ArgumentException("NumberOfSeats required")
                ),

                VehicleType.Truck => new Truck(
                    cmd.Id,
                    cmd.Manufacturer,
                    cmd.Model,
                    cmd.Year,
                    cmd.StartingBid,
                    cmd.LoadCapacity ?? throw new ArgumentException("LoadCapacity required")
                ),

                VehicleType.Hatchback => new Hatchback(
                    cmd.Id,
                    cmd.Manufacturer,
                    cmd.Model,
                    cmd.Year,
                    cmd.StartingBid,
                    cmd.NumberOfDoors ?? throw new ArgumentException("NumberOfDoors required")
                ),

                _ => throw new ArgumentException("Invalid vehicle type")
            };
        }
    }
}
