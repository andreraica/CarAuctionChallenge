namespace Constellation.Domains.Auction.Domain.Entities.Vehicles
{
    public abstract class Vehicle
    {
        public string Id { get; protected set; }
        public string Manufacturer { get; protected set; }
        public string Model { get; protected set; }
        public int Year { get; protected set; }
        public decimal StartingBid { get; protected set; }

        protected Vehicle(
            string id,
            string manufacturer,
            string model,
            int year,
            decimal startingBid)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("Id cannot be empty");

            if (string.IsNullOrWhiteSpace(manufacturer))
                throw new ArgumentException("Manufacturer cannot be empty");

            if (string.IsNullOrWhiteSpace(model))
                throw new ArgumentException("Model cannot be empty");

            if (year < 1886) // first car invented
                throw new ArgumentException("Invalid year");

            if (startingBid < 0)
                throw new ArgumentException("Starting bid cannot be negative");

            Id = id;
            Manufacturer = manufacturer;
            Model = model;
            Year = year;
            StartingBid = startingBid;
        }
    }
}
