using Constellation.Domains.Auction.Application.Responses;
using AuctionEntity = Constellation.Domains.Auction.Domain.Entities.Auctions.Auction;

namespace Constellation.Domains.Auction.Application.Extensions.Mappings
{
    public static class AuctionResponseExtensions
    {
        public static AuctionResponse ToResponse(this AuctionEntity auction)
        {
            return new AuctionResponse
            {
                Id = auction.Id
            };
        }
    }
}
