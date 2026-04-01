namespace Constellation.Domains.Auction.Domain.Entities.Auctions
{
    public class Bid
    {
        public string Bidder { get; private set; }
        public decimal Amount { get; private set; }
        public DateTime CreatedAt { get; private set; }

        public Bid(string bidder, decimal amount)
        {
            if (string.IsNullOrWhiteSpace(bidder))
                throw new ArgumentException("Bidder is required");

            if (amount <= 0)
                throw new ArgumentException("Bid amount must be greater than zero");

            Bidder = bidder;
            Amount = amount;
            CreatedAt = DateTime.UtcNow;
        }
    }
}