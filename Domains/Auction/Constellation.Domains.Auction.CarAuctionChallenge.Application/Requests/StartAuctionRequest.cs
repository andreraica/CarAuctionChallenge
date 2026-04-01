namespace Constellation.Domains.Auction.Application.Requests
{
    public class StartAuctionRequest
    {
        public string AuctionId { get; set; } = default!;

        public string VehicleId { get; set; } = default!;

        public decimal? StartingBid { get; set; }
    }
}
