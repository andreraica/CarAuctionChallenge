namespace Constellation.Domains.Auction.Application.Requests
{
    public class PlaceBidRequest
    {
        public string AuctionId { get; set; } = default!;
        public string Bidder { get; set; } = default!;
        public decimal Amount { get; set; }
    }
}
