using FluentValidation;

namespace Application.Studios.Commands;

public class DeleteStudioCommandValidator : AbstractValidator<DeleteStudioCommand>
{
    public DeleteStudioCommandValidator()
    {
        RuleFor(x => x.StudioId).NotEmpty();
    }
}