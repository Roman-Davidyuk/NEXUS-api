using FluentValidation;

namespace Application.SystemRequirements.Commands;

public class UpdateSystemRequirementCommandValidator : AbstractValidator<UpdateSystemRequirementCommand>
{
    public UpdateSystemRequirementCommandValidator()
    {
        RuleFor(x => x.SystemRequirementId).NotEmpty();
        RuleFor(x => x.OsVersion).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Processor).NotEmpty().MaximumLength(150);
        RuleFor(x => x.MemoryRamGb).GreaterThan(0);
        RuleFor(x => x.Graphics).NotEmpty().MaximumLength(150);
        RuleFor(x => x.StorageGb).GreaterThan(0);
    }
}