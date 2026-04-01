using Constellation.Domains.Auction.Application.Commands.AddVehicle;
using Constellation.Domains.Auction.Application.Commands.CloseAuction;
using Constellation.Domains.Auction.Application.Commands.PlaceBid;
using Constellation.Domains.Auction.Application.Commands.StartAuction;
using Constellation.Domains.Auction.Application.Queries.SearchVehicles;
using Constellation.Domains.Auction.Data.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Constellation.Domains.Auction.Application.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAuctionApplication(this IServiceCollection services)
        {
            AddHandlers(services);

            services.AddAuctionData();
            return services;
        }

        private static void AddHandlers(IServiceCollection services)
        {
            services.TryAddScoped<ISearchVehiclesQueryHandler, SearchVehiclesQueryHandler>();
            services.TryAddScoped<IAddVehicleCommandHandler, AddVehicleCommandHandler>();
            services.TryAddScoped<ICloseAuctionCommandHandler, CloseAuctionCommandHandler>();
            services.TryAddScoped<IStartAuctionCommandHandler, StartAuctionCommandHandler>();
            services.TryAddScoped<IPlaceBidCommandHandler, PlaceBidCommandHandler>();
        }
    }
}
