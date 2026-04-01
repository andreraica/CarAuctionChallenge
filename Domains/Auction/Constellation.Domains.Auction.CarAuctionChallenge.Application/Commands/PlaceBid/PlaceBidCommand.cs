namespace Constellation.Domains.Auction.Application.Commands.PlaceBid
{
    public class PlaceBidCommand
    {
        public string AuctionId { get; set; } = default!;
        public string Bidder { get; set; } = default!;
        public decimal Amount { get; set; }
    }
}
