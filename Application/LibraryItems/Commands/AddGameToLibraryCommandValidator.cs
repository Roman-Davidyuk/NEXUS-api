using FluentValidation;

namespace Application.LibraryItems.Commands;

public class AddGameToLibraryCommandValidator : AbstractValidator<AddGameToLibraryCommand>
{
    public AddGameToLibraryCommandValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.GameId).NotEmpty();
    }
}