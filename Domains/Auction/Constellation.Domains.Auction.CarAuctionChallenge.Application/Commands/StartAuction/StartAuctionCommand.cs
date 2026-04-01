namespace Constellation.Domains.Auction.Application.Commands.StartAuction
{
    public class StartAuctionCommand
    {
        public string AuctionId { get; set; } = default!;

        public string VehicleId { get; set; } = default!;

        public decimal? StartingBid { get; set; }
    }
}
