using FluentValidation;

namespace Application.GameTags.Commands;

public class AddTagToGameCommandValidator : AbstractValidator<AddTagToGameCommand>
{
    public AddTagToGameCommandValidator()
    {
        RuleFor(x => x.GameId).NotEmpty();
        RuleFor(x => x.TagId).NotEmpty();
    }
}