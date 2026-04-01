using Constellation.Domains.Auction.Data.Interfaces;

namespace Constellation.Domains.Auction.Application.Commands.PlaceBid
{
    public class PlaceBidCommandHandler : IPlaceBidCommandHandler
    {
        private readonly IAuctionRepository _auctionRepository;

        public PlaceBidCommandHandler(IAuctionRepository auctionRepository)
        {
            _auctionRepository = auctionRepository;
        }

        public async Task HandleAsync(PlaceBidCommand command)
        {
            var auction = await _auctionRepository.GetByIdAsync(command.AuctionId);

            if (auction == null)
                throw new InvalidOperationException("Auction not found");

            auction.PlaceBid(command.Bidder, command.Amount);

            await _auctionRepository.UpdateAsync(auction);
        }
    }
}
