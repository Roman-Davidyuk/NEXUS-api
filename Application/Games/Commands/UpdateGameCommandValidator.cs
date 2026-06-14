using FluentValidation;

namespace Application.Games.Commands;

public class UpdateGameCommandValidator : AbstractValidator<UpdateGameCommand>
{
    public UpdateGameCommandValidator()
    {
        RuleFor(x => x.GameId).NotEmpty();
        RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ShortDescription).NotEmpty().MaximumLength(500);
        RuleFor(x => x.FullDescription).NotEmpty();
        RuleFor(x => x.Price).GreaterThanOrEqualTo(0);
    }
}