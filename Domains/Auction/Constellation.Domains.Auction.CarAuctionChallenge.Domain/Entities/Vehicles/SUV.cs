namespace Constellation.Domains.Auction.Domain.Entities.Vehicles
{
    public class SUV : Vehicle
    {
        public int NumberOfSeats { get; private set; }

        public SUV(string id, string manufacturer, string model, int year, decimal startingBid, int numberOfSeats)
            : base(id, manufacturer, model, year, startingBid)
        {
            if (numberOfSeats <= 0)
                throw new ArgumentException("Invalid number of seats");

            NumberOfSeats = numberOfSeats;
        }
    }
}
