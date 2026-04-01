namespace Constellation.Domains.Auction.Domain.Entities.Vehicles
{
    public class Sedan : Vehicle
    {
        public int NumberOfDoors { get; private set; }

        public Sedan(string id, string manufacturer, string model, int year, decimal startingBid, int numberOfDoors)
            : base(id, manufacturer, model, year, startingBid)
        {
            NumberOfDoors = numberOfDoors;
        }
    }
}
