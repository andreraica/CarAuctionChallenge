using Constellation.Domains.Auction.Application.Commands.CloseAuction;
using Constellation.Domains.Auction.Application.Commands.PlaceBid;
using Constellation.Domains.Auction.Application.Commands.StartAuction;
using Constellation.Domains.Auction.Application.Extensions.Mappings;
using Constellation.Domains.Auction.Application.Requests;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CarAuctionChallenge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuctionsController : ControllerBase
    {

        /// <summary>
        /// Creates and starts a new auction for a given vehicle.
        /// </summary>
        [HttpPost("start")]
        public async Task<IActionResult> Start([FromBody] StartAuctionRequest request, 
            [FromServices] IStartAuctionCommandHandler handler,
            [FromServices] IValidator<StartAuctionRequest> validator)
        {
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));

            var command = new StartAuctionCommand()
            {
                AuctionId = request.AuctionId,
                VehicleId = request.VehicleId
            };
            
            var auction = await handler.HandleAsync(command);
            return Created(nameof(Close), auction.ToResponse());
        }

        /// <summary>
        /// Update Auction closing an active auction.
        /// </summary>
        [HttpPut("{auctionId}/close")]
        public async Task<IActionResult> Close(string auctionId, 
            [FromServices] ICloseAuctionCommandHandler handler)
        {
            var command = new CloseAuctionCommand()
            {
                AuctionId = auctionId
            };

            await handler.HandleAsync(command);
            return Ok();
        }

        /// <summary>
        /// Place a bid on an valid auction.
        /// </summary>
        [HttpPost("bid")]
        public async Task<IActionResult> PlaceBid([FromBody] PlaceBidRequest request, 
            [FromServices] IPlaceBidCommandHandler handler,
            [FromServices] IValidator<PlaceBidRequest> validator)
        {
            var validationResult = await validator.ValidateAsync(request);

            if (!validationResult.IsValid)
                return BadRequest(validationResult.Errors.Select(x => x.ErrorMessage));

            var command = new PlaceBidCommand()
            {
                Amount = request.Amount,
                AuctionId = request.AuctionId,
                Bidder = request.Bidder
            };

            await handler.HandleAsync(command);
            return Ok();
        }
    }
}
