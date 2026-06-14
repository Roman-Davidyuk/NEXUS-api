using FluentValidation;

namespace Application.Friendships.Commands;

public class BlockFriendshipCommandValidator : AbstractValidator<BlockFriendshipCommand>
{
    public BlockFriendshipCommandValidator()
    {
        RuleFor(x => x.FriendshipId).NotEmpty();
    }
}