namespace Constellation.Domains.Auction.Domain.Entities.Auctions
{
    public class Auction
    {
        public string Id { get; private set; }
        public string VehicleId { get; private set; }

        public decimal CurrentHighestBid { get; private set; }
        public string? CurrentWinner { get; private set; }

        public bool IsActive { get; private set; }

        private readonly List<Bid> _bids = new();
        public IReadOnlyCollection<Bid> Bids => _bids.AsReadOnly();

        public Auction(string id, string vehicleId, decimal? startingBid = null)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Auction id is required");

            if (string.IsNullOrWhiteSpace(vehicleId))
                throw new ArgumentException("Vehicle id is required");

            Id = id;
            VehicleId = vehicleId;
            CurrentHighestBid = startingBid ?? 0;
            IsActive = true;
        }

        public void Close()
        {
            if (!IsActive)
                throw new InvalidOperationException("Auction is not active");

            IsActive = false;
        }

        public void PlaceBid(string bidderName, decimal amount)
        {
            if (!IsActive)
                throw new InvalidOperationException("Auction is not active");

            if (string.IsNullOrWhiteSpace(bidderName))
                throw new ArgumentException("Bidder Name is required");

            if (amount <= CurrentHighestBid)
                throw new InvalidOperationException($"Bid must be higher than current highest bid {CurrentHighestBid}");

            var bid = new Bid(bidderName, amount);

            _bids.Add(bid);
            CurrentHighestBid = amount;
            CurrentWinner = bidderName;
        }
    }
}