using Constellation.Domains.Auction.Domain.Entities.Vehicles;

namespace Constellation.Domains.Auction.Application.Commands.AddVehicle
{
    public interface IAddVehicleCommandHandler
    {
        Task<Vehicle> HandleAsync(AddVehicleCommand command);
    }
}