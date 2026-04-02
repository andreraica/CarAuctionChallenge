using Constellation.Domains.Auction.Data.Interfaces;
using Constellation.Domains.Auction.Domain.Entities.Vehicles;
using Polly;
using Polly.Retry;
using AuctionEntity = Constellation.Domains.Auction.Domain.Entities.Auctions.Auction;

namespace Constellation.Domains.Auction.Application.Commands.StartAuction
{
    public class StartAuctionCommandHandler : IStartAuctionCommandHandler
    {
        private readonly IAuctionRepository _auctionRepository;
        private readonly IVehicleRepository _vehicleRepository;
        private readonly AsyncRetryPolicy _retryPolicy;

        public StartAuctionCommandHandler(
            IAuctionRepository auctionRepository,
            IVehicleRepository vehicleRepository)
        {
            _auctionRepository = auctionRepository;
            _vehicleRepository = vehicleRepository;

            _retryPolicy = Policy
                .Handle<Exception>()
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromMilliseconds(200 * retryAttempt));
        }

        /// <summary>
        /// Creates and starts a new auction for a given vehicle.
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public async Task<AuctionEntity> HandleAsync(StartAuctionCommand command)
        {
            await CheckAuction(command);
            var vehicle = await CheckVehicleAsync(command);

            var newAuction = new AuctionEntity(command.AuctionId, command.VehicleId, vehicle);

            await _retryPolicy.ExecuteAsync(() => _auctionRepository.AddAsync(newAuction));

            return newAuction;
        }

        /// <summary>
        /// Validate the auction consistence.
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private async Task CheckAuction(StartAuctionCommand command)
        {
            var auction = await _retryPolicy.ExecuteAsync(() => _auctionRepository.GetByIdAsync(command.AuctionId));

            if (auction != null)
            {
                if (auction.IsActive)
                {
                    throw new InvalidOperationException("It is not possible start an ongoing Auction");
                }
                else
                {
                    throw new InvalidOperationException("It is not possible start a closed Auction");
                }
            }
        }

        /// <summary>
        /// Check vehicle is already attached to an auction
        /// </summary>
        /// <param name="vehicle"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private async Task CheckVehicleAuction(Vehicle vehicle)
        {
            var auction = await _retryPolicy.ExecuteAsync(() => _auctionRepository.GetByVehicleIdAsync(vehicle.Id));

            if (auction != null)
            {
                throw new InvalidOperationException($"The vehicle is already attached to auction {auction.Id}. Status: {(auction.IsActive ? "Active" : "Inactive")}");
            }
        }

        /// <summary>
        /// Check vehicle consistense and if it is already attached to an auction
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        private async Task<Vehicle> CheckVehicleAsync(StartAuctionCommand command)
        {
            var vehicle = await _retryPolicy.ExecuteAsync(() => _vehicleRepository.GetByIdAsync(command.VehicleId));

            if (vehicle == null)
            {
                throw new InvalidOperationException("Vehicle does not exist");
            }

            await CheckVehicleAuction(vehicle);

            return vehicle;
        }
    }
}
