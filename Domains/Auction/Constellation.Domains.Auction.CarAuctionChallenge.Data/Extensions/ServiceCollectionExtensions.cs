using Constellation.Domains.Auction.Data.Interfaces;
using Constellation.Domains.Auction.Data.Repositories;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Constellation.Domains.Auction.Data.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddAuctionData(this IServiceCollection services)
        {
            AddRepositories(services);
            return services;
        }

        private static void AddRepositories(IServiceCollection services)
        {
            //In memory DB
            services.TryAddSingleton<IInMemoryDatabase, InMemoryDatabase>();

            //Repositories
            services.TryAddScoped<IVehicleRepository, VehicleRepository>();
            services.TryAddScoped<IAuctionRepository, AuctionRepository>();
        }
    }
}
