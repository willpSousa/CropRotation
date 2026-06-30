using FluentValidation;

namespace CropRotation.Application.Commands.Optimizations.CreateOptimizationRun;

public class CreateOptimizationRunRequestValidator : AbstractValidator<CreateOptimizationRunRequest>
{
    public CreateOptimizationRunRequestValidator()
    {
        RuleFor(x => x.FarmId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.TargetIncome).GreaterThan(0);
        RuleFor(x => x.CropIds).NotEmpty()
            .Must(ids => ids.Count >= 2).WithMessage("At least 2 crops are required.");
        RuleFor(x => x.RiskSteps).InclusiveBetween(2, 100);

        RuleForEach(x => x.MinAreaConstraints)
            .ChildRules(rule =>
            {
                rule.RuleFor(c => c.CropId).GreaterThan(0);
                rule.RuleFor(c => c.MinAreaHa).GreaterThan(0).WithMessage("Minimum area must be positive.");
            });

        RuleFor(x => x).Custom((req, ctx) =>
        {
            if (req.MinAreaConstraints is null) return;
            foreach (var c in req.MinAreaConstraints)
            {
                if (!req.CropIds.Contains(c.CropId))
                    ctx.AddFailure("MinAreaConstraints", $"Crop {c.CropId} is not in the selected crops.");
            }
        });
    }
}
