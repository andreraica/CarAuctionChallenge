using Constellation.Domains.Auction.Domain.Entities.Vehicles;

namespace Constellation.Domains.Auction.Domain.Entities.Auctions
{
    public class Auction
    {
        /// <summary>
        /// Auction unique identifier.
        /// </summary>
        public string Id { get; private set; }
        
        /// <summary>
        /// Vehicle associated to auction.
        /// </summary>
        public Vehicle Vehicle { get; private set; }

        /// <summary>
        /// Maximun bid placed in the auction.
        /// </summary>
        public decimal CurrentHighestBid { get; private set; }

        /// <summary>
        /// bidder name of the current winner of the auction. This is the bidder with the highest bid.
        /// </summary>
        public string? CurrentWinner { get; private set; }

        /// <summary>
        /// Auction status.
        /// </summary>
        public bool IsActive { get; private set; }

        private readonly List<Bid> _bids = new();

        /// <summary>
        /// Bids associated with auction.
        /// </summary>
        public IReadOnlyCollection<Bid> Bids => _bids.AsReadOnly();
        private readonly Lock _lock = new();

        public Auction(string id, Vehicle vehicle)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Auction id is required");

            if (vehicle == null)
                throw new ArgumentException("Vehicle is required");

            Id = id;
            Vehicle = vehicle;
            CurrentHighestBid = vehicle.StartingBid;
            IsActive = true;
        }

        /// <summary>
        /// Close the auction. Once closed, no more bids can be placed.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown if the auction is inactive.</exception>
        public void Close()
        {
            lock (_lock)
            {
                if (!IsActive)
                    throw new InvalidOperationException("Auction is not active");

                IsActive = false;
            }
        }

        /// <summary>
        /// Places a new bid in the active auction.
        /// </summary>
        /// <param name="bidderName">The name of the bidder placing the bid.</param>
        /// <param name="amount">The amount of the bid.</param>
        /// <exception cref="InvalidOperationException">Thrown if the auction bid is invalid.</exception>
        /// <exception cref="ArgumentException">Thrown if some arguments are invalid.</exception>
        public void PlaceBid(string bidderName, decimal amount)
        {
            if (string.IsNullOrWhiteSpace(bidderName))
                throw new ArgumentException("Bidder name is required", nameof(bidderName));

            lock (_lock)
            {
                if (!IsActive)
                    throw new InvalidOperationException("Auction is not active");

                if (amount <= CurrentHighestBid)
                    throw new InvalidOperationException($"Bid must be higher than current highest bid {CurrentHighestBid}");

                var bid = new Bid(bidderName, amount);
                _bids.Add(bid);
                CurrentHighestBid = amount;
                CurrentWinner = bidderName;
            }
        }
    }
}