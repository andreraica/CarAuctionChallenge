using Constellation.Domains.Auction.Application.Requests;
using FluentValidation;

namespace Constellation.Domains.Auction.Application.Validators
{
    public class PlaceBidRequestValidator : AbstractValidator<PlaceBidRequest>
    {
        public PlaceBidRequestValidator()
        {
            RuleFor(x => x.AuctionId)
                .NotEmpty()
                .WithMessage("AuctionId is required.");

            RuleFor(x => x.Bidder)
                .NotEmpty()
                .WithMessage("Bidder is required.")
                .MaximumLength(100);

            RuleFor(x => x.Amount)
                .GreaterThan(0)
                .WithMessage("Amount must be greater than 0.");
        }
    }
}
