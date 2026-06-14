using FluentValidation;

namespace Application.UserProfiles.Commands;

public class UploadBackgroundCommandValidator : AbstractValidator<UploadBackgroundCommand>
{
    public UploadBackgroundCommandValidator()
    {
        RuleFor(x => x.UserProfileId).NotEmpty();
        RuleFor(x => x.FileStream).NotNull();
        RuleFor(x => x.FileName).NotEmpty();
        RuleFor(x => x.ContentType).NotEmpty().Must(x => x.StartsWith("image/")).WithMessage("File must be an image.");
    }
}