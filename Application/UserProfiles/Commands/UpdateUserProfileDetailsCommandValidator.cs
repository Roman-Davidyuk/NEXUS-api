using FluentValidation;

namespace Application.UserProfiles.Commands;

public class UpdateUserProfileDetailsCommandValidator : AbstractValidator<UpdateUserProfileDetailsCommand>
{
    public UpdateUserProfileDetailsCommandValidator()
    {
        RuleFor(x => x.UserProfileId).NotEmpty();
        
        RuleFor(x => x.DisplayName)
            .NotEmpty().WithMessage("Display name is required.")
            .MaximumLength(100).WithMessage("Display name must not exceed 100 characters.");

        RuleFor(x => x.Bio)
            .MaximumLength(1000).WithMessage("Bio must not exceed 1000 characters.");
    }
}