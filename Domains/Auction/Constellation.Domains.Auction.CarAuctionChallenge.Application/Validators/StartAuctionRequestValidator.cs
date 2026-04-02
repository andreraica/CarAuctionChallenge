using Constellation.Domains.Auction.Application.Requests;
using FluentValidation;

namespace Constellation.Domains.Auction.Application.Validators
{
    public class StartAuctionRequestValidator : AbstractValidator<StartAuctionRequest>
    {
        public StartAuctionRequestValidator()
        {
            RuleFor(x => x.AuctionId)
                .NotEmpty()
                .WithMessage("AuctionId is required.");

            RuleFor(x => x.VehicleId)
                .NotEmpty()
                .WithMessage("VehicleId is required.");

            RuleFor(x => x.StartingBid)
                .GreaterThan(0)
                .When(x => x.StartingBid.HasValue)
                .WithMessage("StartingBid must be greater than 0 when provided.");
        }
    }
}
