using FluentValidation;

namespace CropRotation.Application.Commands.Crops.CreateCrop;

public class CreateCropRequestValidator : AbstractValidator<CreateCropRequest>
{
    public CreateCropRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Code).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Description).MaximumLength(1000).When(x => x.Description != null);
    }
}
