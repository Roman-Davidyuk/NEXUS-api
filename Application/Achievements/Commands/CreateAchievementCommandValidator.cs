using FluentValidation;

namespace Application.Achievements.Commands;

public class CreateAchievementCommandValidator : AbstractValidator<CreateAchievementCommand>
{
    public CreateAchievementCommandValidator()
    {
        RuleFor(x => x.GameId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(500);
        
        RuleFor(x => x.FileName)
            .NotEmpty()
            .When(x => x.IconFile != null)
            .WithMessage("File name is required when an icon is uploaded");

        RuleFor(x => x.ContentType)
            .NotEmpty()
            .When(x => x.IconFile != null)
            .Must(x => x.StartsWith("image/") || x == "application/octet-stream")
            .When(x => x.IconFile != null && x.ContentType != null)
            .WithMessage("File must be an image");
    }
}