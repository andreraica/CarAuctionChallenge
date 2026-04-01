Think about scale it was developed using .Net core to use containers in the future
API was used as a distributed system to be used globaly
The domains was created thinking about grow with another boundaries
CQRS was applied to segregate read and writes, helping to organizate the use cases and single responsability.
I applied polly retries to increase the basic resilience
The code was commented to supply daughts about the utilization choice
Added Swagger in development environment - http://localhost:5013/swagger


Add Vehicle

POST api/vehicles

{
  "id": "CAR1",
  "manufacturer": "TOYOTA",
  "model": "AURIS",
  "year": 2018,
  "startingBid": 10000,
  "type": 1,
  "numberOfDoors": 5,
  "numberOfSeats": 4,
  "loadCapacity": 10
}

{
  "id": "CAR2",
  "manufacturer": "TOYOTA",
  "model": "AURIS",
  "year": 2018,
  "startingBid": 10000,
  "type": 2,
  "numberOfDoors": 5,
  "numberOfSeats": 4,
  "loadCapacity": 10
}

GET /api/Vehicles/search?manufacturer=TOYOTA


POST api/auctions/start

{
  "auctionId": "AUC1",
  "vehicleId": "CAR1",
  "startingBid": 1000
}

PUT /api/Auctions/AUC1/close





Data layer was not applied unit test due the simplicity, other scenarios with logic tests was applied
It was not applied security policy, that could be a JWT using [authorize] in a controller base
Database was not applied, it was used a singleton class, just to store data in memory for the demo
It was not prepared to use secure connection using https
It not was applied 'mapping' duo the simple complexity of the project 

