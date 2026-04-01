using Constellation.Domains.Auction.Data.Interfaces;

namespace Constellation.Domains.Auction.Application.Commands.CloseAuction
{
    public class CloseAuctionCommandHandler : ICloseAuctionCommandHandler
    {
        private readonly IAuctionRepository _auctionRepository;

        public CloseAuctionCommandHandler(IAuctionRepository auctionRepository)
        {
            _auctionRepository = auctionRepository;
        }

        public async Task HandleAsync(CloseAuctionCommand command)
        {
            var auction = await _auctionRepository.GetByIdAsync(command.AuctionId);

            if (auction == null)
                throw new InvalidOperationException("Auction not found");

            auction.Close();

            await _auctionRepository.UpdateAsync(auction);
        }
    }
}
