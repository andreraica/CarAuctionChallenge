namespace Constellation.Domains.Auction.Domain.Entities.Vehicles
{
    public class Truck : Vehicle
    {
        public decimal LoadCapacity { get; private set; }

        public Truck(string id, string manufacturer, string model, int year, decimal startingBid, decimal loadCapacity)
            : base(id, manufacturer, model, year, startingBid)
        {
            if (loadCapacity <= 0)
                throw new ArgumentException("Invalid load capacity");

            LoadCapacity = loadCapacity;
        }
    }
}
