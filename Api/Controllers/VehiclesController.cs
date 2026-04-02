using Constellation.Domains.Auction.Application.Commands.AddVehicle;
using Constellation.Domains.Auction.Application.Extensions.Mappings;
using Constellation.Domains.Auction.Application.Queries.SearchVehicles;
using Constellation.Domains.Auction.Application.Requests;
using Constellation.Domains.Auction.Domain.Enums;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CarAuctionChallenge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VehiclesController : ControllerBase
    {
        /// <summary>
        /// Search for vehicles on the auction system.
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> SearchAsync(
            [FromQuery] string? manufacturer,
            [FromQuery] string? model,
            [FromQuery] int? year,
            [FromQuery] EVehicleType? type,
            [FromServices] ISearchVehiclesQueryHandler _handler)
        {
            var query = new SearchVehiclesQuery
            {
                Manufacturer = manufacturer,
                Model = model,
                Year = year,
                Type = type
            };

            var result = await _handler.HandleAsync(query);

            return Ok(result.ToResponse());
        }

        /// <summary>
        /// Add New Vehicle to the auction system
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] AddVehicleRequest request, 
            [FromServices] IAddVehicleCommandHandler _handler,
            [FromServices] IValidator<AddVehicleRequest> validator)
        {
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));

            var command = new AddVehicleCommand()
            {
                Id = request.Id,
                Manufacturer = request.Manufacturer,
                LoadCapacity = request.LoadCapacity,
                Model = request.Model,
                Year = request.Year,
                Type = request.Type,
                NumberOfDoors = request.NumberOfDoors,
                NumberOfSeats = request.NumberOfSeats,
                StartingBid = request.StartingBid
            };

            var vehicle = await _handler.HandleAsync(command);

            return Created(nameof(SearchAsync), vehicle.ToResponse());
        }
    }
}
