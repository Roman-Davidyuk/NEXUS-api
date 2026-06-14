using FluentValidation;

namespace Application.Achievements.Commands;

public class UploadAchievementIconCommandValidator : AbstractValidator<UploadAchievementIconCommand>
{
    public UploadAchievementIconCommandValidator()
    {
        RuleFor(x => x.AchievementId).NotEmpty();
        RuleFor(x => x.IconFile).NotNull().WithMessage("Icon file is required");
        RuleFor(x => x.FileName).NotEmpty();
        RuleFor(x => x.ContentType)
            .NotEmpty()
            .Must(x => x.StartsWith("image/") || x == "application/octet-stream")
            .WithMessage("File must be a valid image format");
    }
}