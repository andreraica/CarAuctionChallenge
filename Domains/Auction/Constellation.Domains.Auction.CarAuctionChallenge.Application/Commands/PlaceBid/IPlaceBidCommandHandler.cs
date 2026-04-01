namespace Constellation.Domains.Auction.Application.Commands.PlaceBid
{
    public interface IPlaceBidCommandHandler
    {
        Task HandleAsync(PlaceBidCommand command);
    }
}