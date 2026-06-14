using FluentValidation;

namespace Application.Friendships.Commands;

public class SendFriendRequestCommandValidator : AbstractValidator<SendFriendRequestCommand>
{
    public SendFriendRequestCommandValidator()
    {
        RuleFor(x => x.RequesterId).NotEmpty();
        RuleFor(x => x.AddresseeId).NotEmpty();
    }
}