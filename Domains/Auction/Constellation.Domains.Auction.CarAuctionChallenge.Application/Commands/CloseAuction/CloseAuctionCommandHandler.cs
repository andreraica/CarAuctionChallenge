using Constellation.Domains.Auction.Data.Interfaces;
using Polly;
using Polly.Retry;

namespace Constellation.Domains.Auction.Application.Commands.CloseAuction
{
    public class CloseAuctionCommandHandler : ICloseAuctionCommandHandler
    {
        private readonly IAuctionRepository _auctionRepository;
        private readonly AsyncRetryPolicy _retryPolicy;

        public CloseAuctionCommandHandler(IAuctionRepository auctionRepository)
        {
            _auctionRepository = auctionRepository;

            _retryPolicy = Policy
                .Handle<Exception>()
                .WaitAndRetryAsync(3, retryAttempt => TimeSpan.FromMilliseconds(200 * retryAttempt));
        }

        /// <summary>
        /// Closes an active auction.
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        /// <exception cref="InvalidOperationException"></exception>
        public async Task HandleAsync(CloseAuctionCommand command)
        {
            var auction = await _retryPolicy.ExecuteAsync(() => _auctionRepository.GetByIdAsync(command.AuctionId));

            if (auction == null)
                throw new InvalidOperationException("Auction not found");

            auction.Close();

            await _retryPolicy.ExecuteAsync(() => _auctionRepository.UpdateAsync(auction));
        }
    }
}
