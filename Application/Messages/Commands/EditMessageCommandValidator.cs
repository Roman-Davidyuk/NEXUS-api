using FluentValidation;

namespace Application.Messages.Commands;

public class EditMessageCommandValidator : AbstractValidator<EditMessageCommand>
{
    public EditMessageCommandValidator()
    {
        RuleFor(x => x.MessageId).NotEmpty();
        RuleFor(x => x.NewContent).NotEmpty().MaximumLength(2000);
    }
}