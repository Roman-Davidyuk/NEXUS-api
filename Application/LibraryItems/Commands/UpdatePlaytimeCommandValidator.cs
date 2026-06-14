using FluentValidation;

namespace Application.LibraryItems.Commands;

public class UpdatePlaytimeCommandValidator : AbstractValidator<UpdatePlaytimeCommand>
{
    public UpdatePlaytimeCommandValidator()
    {
        RuleFor(x => x.LibraryItemId).NotEmpty();
        RuleFor(x => x.AddedMinutes)
            .GreaterThan(0).WithMessage("Added minutes must be greater than zero.");
    }
}