using AuctionEntity = Constellation.Domains.Auction.Domain.Entities.Auctions.Auction;

namespace Constellation.Domains.Auction.Application.Commands.StartAuction
{
    public interface IStartAuctionCommandHandler
    {
        Task<AuctionEntity> HandleAsync(StartAuctionCommand command);
    }
}