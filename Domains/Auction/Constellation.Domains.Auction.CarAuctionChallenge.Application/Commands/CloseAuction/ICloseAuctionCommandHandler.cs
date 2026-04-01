namespace Constellation.Domains.Auction.Application.Commands.CloseAuction
{
    public interface ICloseAuctionCommandHandler
    {
        Task HandleAsync(CloseAuctionCommand command);
    }
}