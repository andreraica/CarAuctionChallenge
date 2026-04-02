# About Project

This is a Auction API project developed using .NET Core. The API allows users to manage vehicles, start auctions, place bids, and close auctions. 
The project was designed with scalability and maintainability in mind, following best practices such as Domain-Driven Design (DDD) and the CQRS pattern.


# Scalability & Architectural Considerations

The project was designed with scalability and future growth in mind:

* Containerization Ready
The application was developed using .NET Core, enabling easy adoption of containerization technologies (e.g., Docker) in the future.

* Distributed API Design
The API was designed to support a distributed architecture, allowing it to be deployed and consumed globally.

* Domain-Driven Design (DDD)
The domain structure was created with extensibility in mind, allowing the system to grow by introducing new bounded contexts without impacting existing ones.

* CQRS Pattern
The CQRS (Command Query Responsibility Segregation) pattern was applied to separate read and write operations. This improves organization of use cases and reinforces the Single Responsibility Principle.

* Resilience with Polly
Retry policies were implemented using Polly to provide basic resilience and improve fault tolerance in transient failure scenarios.

* Swagger Documentation
Swagger was added and is available in the development environment for API exploration and testing:
http://localhost:5013/swagger

---

# API Endpoints

## Add Vehicles

**POST** api/vehicles

Example: SUV

```json
{
  "id": "SUV1",
  "manufacturer": "TOYOTA",
  "model": "CROSS",
  "year": 2026,
  "startingBid": 10000,
  "type": 1,
  "numberOfSeats": 7
}
```

Example: SEDAN

```json
{
  "id": "SED1",
  "manufacturer": "TOYOTA",
  "model": "COROLLA",
  "year": 2025,
  "startingBid": 5000,
  "type": 0,
  "numberOfDoors": 5
}
```

Example: TRUCK

```json
{
  "id": "TRC1",
  "manufacturer": "TOYOTA",
  "model": "TACOMA",
  "year": 2024,
  "startingBid": 20000,
  "type": 2,
  "loadCapacity": 1500
}
```

## Vehicles

**GET** /api/Vehicles/search?manufacturer=TOYOTA

## Start Auction

**POST** api/auctions/start

```json
{
  "auctionId": "AUC1",
  "vehicleId": "SUV1",
  "startingBid": 1000
}
```

## Place a Bid

**POST** api/Auctions/bid

```json
{
  "auctionId": "AUC1",
  "bidder": "ANDRE",
  "amount": 10001
}
```

## Close Auction

**PUT** /api/Auctions/AUC1/close

---

Limitations / Not Implemented

The following aspects were not implemented in this project:

* Data Layer Unit Tests
Unit tests were not applied to the data layer due to its simplicity. However, unit tests were implemented for other components that contain business logic.

* Security
No security policies were implemented. A possible improvement would be to use JWT authentication with [Authorize] attributes applied to a base controller.

* Database
A database was not used. Instead, a singleton in-memory class was implemented to store data for demonstration purposes.

* HTTPS Configuration
The application was not configured to enforce secure connections (HTTPS).

* Object Mapping
Mapping (e.g., using a mapper or transformation layer) was not implemented due to the low complexity of the project.

* Monitoring log

