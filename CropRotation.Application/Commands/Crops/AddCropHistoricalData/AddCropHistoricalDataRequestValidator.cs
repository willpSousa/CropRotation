using CropRotation.Application.Common;
using FluentValidation;

namespace CropRotation.Application.Commands.Crops.AddCropHistoricalData;

public class AddCropHistoricalDataRequestValidator : AbstractValidator<AddCropHistoricalDataRequest>
{
    public AddCropHistoricalDataRequestValidator()
    {
        RuleFor(x => x.CropId).GreaterThan(0);
        RuleFor(x => x.Year).InclusiveBetween(1900, DateTime.UtcNow.Year);
        RuleFor(x => x.Safra).NotEmpty().MaximumLength(20);
        RuleFor(x => x.UF)
            .NotEmpty()
            .Length(2)
            .Must(uf => BrazilianStates.AllUFs.Contains(uf.ToUpperInvariant()))
            .WithMessage("UF must be a valid Brazilian state abbreviation (e.g., SP, MT, RS).");
        RuleFor(x => x.YieldKgPerHa).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PricePerKg).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CostPerHa).GreaterThanOrEqualTo(0);
    }
}
