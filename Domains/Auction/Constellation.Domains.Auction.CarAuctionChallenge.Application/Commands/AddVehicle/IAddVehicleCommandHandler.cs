namespace Constellation.Domains.Auction.Application.Commands.AddVehicle
{
    public interface IAddVehicleCommandHandler
    {
        Task HandleAsync(AddVehicleCommand command);
    }
}