using FluentValidation;

namespace Application.SystemRequirements.Commands;

public class CreateSystemRequirementCommandValidator : AbstractValidator<CreateSystemRequirementCommand>
{
    public CreateSystemRequirementCommandValidator()
    {
        RuleFor(x => x.GameId).NotEmpty();
        
        RuleFor(x => x.RequirementType)
            .NotEmpty()
            .Must(type => type == "Minimum" || type == "Recommended")
            .WithMessage("Requirement type must be either 'Minimum' or 'Recommended'.");

        RuleFor(x => x.OsVersion).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Processor).NotEmpty().MaximumLength(150);
        RuleFor(x => x.MemoryRamGb).GreaterThan(0);
        RuleFor(x => x.Graphics).NotEmpty().MaximumLength(150);
        RuleFor(x => x.StorageGb).GreaterThan(0);
    }
}