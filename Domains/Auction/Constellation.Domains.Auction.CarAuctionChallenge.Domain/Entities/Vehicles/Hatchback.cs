namespace Constellation.Domains.Auction.Domain.Entities.Vehicles
{
    public class Hatchback : Vehicle
    {
        public int NumberOfDoors { get; private set; }

        public Hatchback(string id, string manufacturer, string model, int year, decimal startingBid, int numberOfDoors)
            : base(id, manufacturer, model, year, startingBid)
        {
            if (numberOfDoors <= 0)
                throw new ArgumentException("Invalid number of doors");
            
            NumberOfDoors = numberOfDoors;
        }
    }
}
