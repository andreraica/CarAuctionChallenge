# About Project

This project is an Auction API built with .NET Core, designed to manage vehicles, initiate auctions, handle bids, and close auction processes.

It was developed with a strong focus on scalability and maintainability, leveraging best practices such as Domain-Driven Design (DDD) and the CQRS pattern to ensure clear separation of concerns and a well-structured architecture.

After start the project access the Swagger: **http://localhost:5013/swagger**

# Project Considerations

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

* Thread Safety
Some methods were implemented with thread safety in mind, ensuring that the application can handle concurrent requests
 
* Fluent Validation
Fluent Validation was used to implement validation rules for incoming requests, ensuring data integrity and providing clear

* Unit tests
Unit tests were implemented for the application and domain, covering the main use cases and ensuring that the business logic is correctly executed, using xUnit as the testing framework and Moq for mocking dependencies.

* Extensions
Extensions were implemented to enhance the readability and maintainability of the codebase, allowing for cleaner and more expressive code.

* Swagger Documentation
Swagger was added and is available in the development environment for API exploration and testing:
http://localhost:5013/swagger

In general the project was guided by the specifications with some extra validations, properties

# Limitations / Not Implemented

The following aspects were not implemented in this project:

* Data Layer Unit Tests
Unit tests were not applied to the data layer in full due to its simplicity. However, unit tests were implemented for other components that contain business logic.

* Security
No security policies were implemented. A possible improvement would be to use JWT authentication with [Authorize] attributes applied to a base controller.

* Database
A database was not used. Instead, a singleton in-memory class was implemented to store data for demonstration purposes.

* HTTPS Configuration
The application was not configured to enforce secure connections (HTTPS).

* Complec Object Mapping
Mapping (e.g., using a mapper or transformation layer) was not implemented due to the low complexity of the project.

* Monitoring log
Basic monitoring/logging/tracing should be added for production readiness.

# API Endpoints

Follow the APIs endpoints and the base test flow:

http://localhost:5013/swagger

## Add Vehicles

Add vehicle into auction system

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

## Search Vehicles (OPTIONAL)

**GET** /api/Vehicles/search?manufacturer=TOYOTA

## Start Auction

Creates and start the Auction

**POST** api/auctions/start

```json
{
  "auctionId": "AUC1",
  "vehicleId": "SUV1"
}
```

## Place a Bid

Place an auction bid

**POST** api/Auctions/bid

```json
{
  "auctionId": "AUC1",
  "bidder": "ANDRE",
  "amount": 10001
}
```

## Close Auction

Closes the auction

**PUT** /api/Auctions/AUC1/close

