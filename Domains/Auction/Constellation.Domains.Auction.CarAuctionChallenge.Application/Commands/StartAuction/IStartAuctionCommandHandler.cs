namespace Constellation.Domains.Auction.Application.Commands.StartAuction
{
    public interface IStartAuctionCommandHandler
    {
        Task HandleAsync(StartAuctionCommand command);
    }
}