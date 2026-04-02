using Constellation.Domains.Auction.Application.Requests;
using Constellation.Domains.Auction.Domain.Enums;
using FluentValidation;

namespace Constellation.Domains.Auction.Application.Validators
{
    public class AddVehicleRequestValidator : AbstractValidator<AddVehicleRequest>
    {
        public AddVehicleRequestValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.Manufacturer)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Model)
                .NotEmpty()
                .MaximumLength(100);

            RuleFor(x => x.Year)
                .InclusiveBetween(1886, DateTime.UtcNow.Year); 

            RuleFor(x => x.Type)
                .IsInEnum();

            RuleFor(x => x.StartingBid)
                .GreaterThan(0)
                .WithMessage("StartingBid must be greater than 0 when provided.");

            // Specific types validations
            When(x => x.Type == EVehicleType.Sedan || x.Type == EVehicleType.Hatchback, () =>
            {
                RuleFor(x => x.NumberOfDoors)
                    .NotNull()
                    .GreaterThan(0)
                    .WithMessage("Number of doors is required for Sedan and Hatchback.");
            });

            When(x => x.Type == EVehicleType.SUV, () =>
            {
                RuleFor(x => x.NumberOfSeats)
                    .NotNull()
                    .GreaterThan(0)
                    .WithMessage("Number of seats is required for SUV.");
            });

            When(x => x.Type == EVehicleType.Truck, () =>
            {
                RuleFor(x => x.LoadCapacity)
                    .NotNull()
                    .GreaterThan(0)
                    .WithMessage("Load capacity is required for Truck.");
            });
        }
    }
}
