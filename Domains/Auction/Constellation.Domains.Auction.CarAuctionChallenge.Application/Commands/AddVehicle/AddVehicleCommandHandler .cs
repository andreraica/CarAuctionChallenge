using Constellation.Domains.Auction.Data.Interfaces;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using Constellation.Domains.Auction.Domain.Enums;
using Polly;
using Polly.Retry;

namespace Constellation.Domains.Auction.Application.Commands.AddVehicle
{
    public class AddVehicleCommandHandler : IAddVehicleCommandHandler
    {
        private readonly IVehicleRepository _repository;
        private readonly AsyncRetryPolicy _retryPolicy;

        public AddVehicleCommandHandler(IVehicleRepository repository)
        {
            _repository = repository;

            _retryPolicy = Policy
                .Handle<Exception>()
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromMilliseconds(200 * retryAttempt));
        }

        public async Task HandleAsync(AddVehicleCommand command)
        {
            var existing = await _retryPolicy.ExecuteAsync(() => _repository.GetByIdAsync(command.Id));
            
            if (existing != null)
                throw new InvalidOperationException("Vehicle with same id already exists");

            var vehicle = AddVehicle(command);

            await _retryPolicy.ExecuteAsync(() => _repository.AddAsync(vehicle));
        }

        private Vehicle AddVehicle(AddVehicleCommand cmd)
        {
            return cmd.Type switch
            {
                EVehicleType.Sedan => new Sedan(
                    cmd.Id,
                    cmd.Manufacturer,
                    cmd.Model,
                    cmd.Year,
                    cmd.StartingBid,
                    cmd.NumberOfDoors ?? throw new ArgumentException("NumberOfDoors required")
                ),

                EVehicleType.SUV => new SUV(
                    cmd.Id,
                    cmd.Manufacturer,
                    cmd.Model,
                    cmd.Year,
                    cmd.StartingBid,
                    cmd.NumberOfSeats ?? throw new ArgumentException("NumberOfSeats required")
                ),

                EVehicleType.Truck => new Truck(
                    cmd.Id,
                    cmd.Manufacturer,
                    cmd.Model,
                    cmd.Year,
                    cmd.StartingBid,
                    cmd.LoadCapacity ?? throw new ArgumentException("LoadCapacity required")
                ),

                EVehicleType.Hatchback => new Hatchback(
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
