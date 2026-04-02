namespace Constellation.Domains.Auction.Domain.Entities.Auctions
{
    public class Bid
    {
        public string BidderName { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public Bid(string bidderName, decimal amount)
        {
            if (string.IsNullOrWhiteSpace(bidderName))
                throw new ArgumentException("Bidder name is required");

            if (amount <= 0)
                throw new ArgumentException("Bid amount must be greater than zero");

            BidderName = bidderName;
            Amount = amount;
            CreatedAt = DateTime.UtcNow;
        }
    }
}