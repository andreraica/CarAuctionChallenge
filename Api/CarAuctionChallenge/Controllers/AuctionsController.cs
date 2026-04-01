using Constellation.Domains.Auction.Application.Commands.CloseAuction;
using Constellation.Domains.Auction.Application.Commands.PlaceBid;
using Constellation.Domains.Auction.Application.Commands.StartAuction;
using Constellation.Domains.Auction.Application.Requests;
using Microsoft.AspNetCore.Mvc;

namespace CarAuctionChallenge.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuctionsController : ControllerBase
    {
        [HttpPost("start")]
        public async Task<IActionResult> Start([FromBody] StartAuctionRequest startAuctionRequest, [FromServices] IStartAuctionCommandHandler handler)
        {
            var command = new StartAuctionCommand()
            {
                AuctionId = startAuctionRequest.AuctionId,
                VehicleId = startAuctionRequest.VehicleId,
                StartingBid = startAuctionRequest.StartingBid
            };
            
            await handler.HandleAsync(command);
            return Ok();
        }

        [HttpPut("{auctionId}/close")]
        public async Task<IActionResult> Close(string auctionId, [FromServices] ICloseAuctionCommandHandler handler)
        {
            var command = new CloseAuctionCommand()
            {
                AuctionId = auctionId
            };

            await handler.HandleAsync(command);
            return Ok();
        }

        [HttpPost("bid")]
        public async Task<IActionResult> PlaceBid([FromBody] PlaceBidRequest request, [FromServices] IPlaceBidCommandHandler handler)
        {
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
