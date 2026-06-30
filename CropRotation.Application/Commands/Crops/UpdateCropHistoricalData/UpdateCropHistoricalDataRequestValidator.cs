using FluentValidation;

namespace CropRotation.Application.Commands.Crops.UpdateCropHistoricalData;

public class UpdateCropHistoricalDataRequestValidator : AbstractValidator<UpdateCropHistoricalDataRequest>
{
    public UpdateCropHistoricalDataRequestValidator()
    {
        RuleFor(x => x.CropId).GreaterThan(0);
        RuleFor(x => x.HistoryId).GreaterThan(0);
        RuleFor(x => x.Safra).NotEmpty().MaximumLength(20);
        RuleFor(x => x.YieldKgPerHa).GreaterThanOrEqualTo(0);
        RuleFor(x => x.PricePerKg).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CostPerHa).GreaterThanOrEqualTo(0);
    }
}
