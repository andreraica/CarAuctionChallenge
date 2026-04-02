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

        /// <summary>
        /// Add vehicle into the system.
        /// </summary>
        /// <param name="command">Vehicle command data info</param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task<Vehicle> HandleAsync(AddVehicleCommand command)
        {
            var existing = await _retryPolicy.ExecuteAsync(() => _repository.GetByIdAsync(command.Id));
            
            if (existing != null)
                throw new InvalidOperationException("Vehicle with same id already exists");

            var vehicle = AddVehicle(command);

            await _retryPolicy.ExecuteAsync(() => _repository.AddAsync(vehicle));

            return vehicle;
        }

        /// <summary>
        /// Creates a new vehicle instance based on the specified command type parameters.
        /// </summary>
        /// <param name="command">An object containing the details required to construct the vehicle</param>
        /// <returns>A new instance of a vehicle corresponding to the type and parameters specified in the command.</returns>
        /// <exception cref="ArgumentException">Thrown if required type-specific parameters are missing from the command, or if the vehicle type is invalid.</exception>
        private Vehicle AddVehicle(AddVehicleCommand command)
        {
            return command.Type switch
            {
                EVehicleType.Sedan => new Sedan(
                    command.Id,
                    command.Manufacturer,
                    command.Model,
                    command.Year,
                    command.StartingBid,
                    command.NumberOfDoors ?? throw new ArgumentException("NumberOfDoors required")
                ),

                EVehicleType.SUV => new SUV(
                    command.Id,
                    command.Manufacturer,
                    command.Model,
                    command.Year,
                    command.StartingBid,
                    command.NumberOfSeats ?? throw new ArgumentException("NumberOfSeats required")
                ),

                EVehicleType.Truck => new Truck(
                    command.Id,
                    command.Manufacturer,
                    command.Model,
                    command.Year,
                    command.StartingBid,
                    command.LoadCapacity ?? throw new ArgumentException("LoadCapacity required")
                ),

                EVehicleType.Hatchback => new Hatchback(
                    command.Id,
                    command.Manufacturer,
                    command.Model,
                    command.Year,
                    command.StartingBid,
                    command.NumberOfDoors ?? throw new ArgumentException("NumberOfDoors required")
                ),

                _ => throw new ArgumentException("Invalid vehicle type")
            };
        }
    }
}
