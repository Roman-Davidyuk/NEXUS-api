using FluentValidation;

namespace Application.Studios.Commands;

public class UpdateStudioCommandValidator : AbstractValidator<UpdateStudioCommand>
{
    public UpdateStudioCommandValidator()
    {
        RuleFor(x => x.StudioId).NotEmpty();
        
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Studio title is required.")
            .MaximumLength(100).WithMessage("Title must not exceed 100 characters.");

        RuleFor(x => x.Description)
            .MaximumLength(2000).WithMessage("Description must not exceed 2000 characters.");
    }
}