using FluentValidation;

namespace Application.Friendships.Commands;

public class AcceptFriendRequestCommandValidator : AbstractValidator<AcceptFriendRequestCommand>
{
    public AcceptFriendRequestCommandValidator()
    {
        RuleFor(x => x.FriendshipId).NotEmpty();
    }
}