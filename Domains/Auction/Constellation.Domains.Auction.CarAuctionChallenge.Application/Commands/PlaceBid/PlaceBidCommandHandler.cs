using Constellation.Domains.Auction.Data.Interfaces;
using Polly;
using Polly.Retry;

namespace Constellation.Domains.Auction.Application.Commands.PlaceBid
{
    public class PlaceBidCommandHandler : IPlaceBidCommandHandler
    {
        private readonly IAuctionRepository _auctionRepository;
        private readonly AsyncRetryPolicy _retryPolicy;

        public PlaceBidCommandHandler(IAuctionRepository auctionRepository)
        {
            _auctionRepository = auctionRepository;

            _retryPolicy = Policy
                .Handle<Exception>()
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromMilliseconds(200 * retryAttempt));
        }

        /// <summary>
        /// Place a bid on an valid auction.
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task HandleAsync(PlaceBidCommand command)
        {
            var auction = await _retryPolicy.ExecuteAsync(() => _auctionRepository.GetByIdAsync(command.AuctionId));

            if (auction == null)
                throw new InvalidOperationException("Auction not found");

            auction.PlaceBid(command.Bidder, command.Amount);

            await _retryPolicy.ExecuteAsync(() => _auctionRepository.UpdateAsync(auction));
        }
    }
}
