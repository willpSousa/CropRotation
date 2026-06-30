using CropRotation.Application.Common;
using FluentValidation;

namespace CropRotation.Application.Commands.Farms.UpdateFarm;

public class UpdateFarmRequestValidator : AbstractValidator<UpdateFarmRequest>
{
    public UpdateFarmRequestValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TotalAreaHa).GreaterThan(0).WithMessage("Total area must be greater than zero.");
        RuleFor(x => x.UF)
            .NotEmpty()
            .Length(2)
            .Must(uf => BrazilianStates.AllUFs.Contains(uf.ToUpperInvariant()))
            .WithMessage("UF must be a valid Brazilian state abbreviation (e.g., SP, MT, RS).");
        RuleFor(x => x.Location).MaximumLength(500).When(x => x.Location != null);
    }
}
