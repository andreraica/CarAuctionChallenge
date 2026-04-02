using Constellation.Domains.Auction.Data.Interfaces;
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

        public async Task HandleAsync(StartAuctionCommand command)
        {
            await CheckAuction(command);
            await CheckVehicleAsync(command);

            var newAuction = new AuctionEntity(command.AuctionId, command.VehicleId, command.StartingBid);

            await _retryPolicy.ExecuteAsync(() => _auctionRepository.AddAsync(newAuction));
        }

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

        private async Task CheckVehicleAuction(Domain.Entities.Vehicles.Vehicle vehicle)
        {
            var auction = await _retryPolicy.ExecuteAsync(() => _auctionRepository.GetByVehicleIdAsync(vehicle.Id));

            if (auction != null)
            {
                throw new InvalidOperationException($"The vehicle is already attached to auction {auction.Id}. Status: {(auction.IsActive ? "Active" : "Inactive")}");
            }
        }

        private async Task CheckVehicleAsync(StartAuctionCommand command)
        {
            var vehicle = await _retryPolicy.ExecuteAsync(() => _vehicleRepository.GetByIdAsync(command.VehicleId));

            if (vehicle == null)
            {
                throw new InvalidOperationException("Vehicle does not exist");
            }

            await CheckVehicleAuction(vehicle);
        }
    }
}
