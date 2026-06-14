using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Friendships.Exceptions;
using Domain.Friendships;
using MediatR;

namespace Application.Friendships.Commands;

public record BlockFriendshipCommand : IRequest<Result<Friendship, FriendshipExceptions>>
{
    public required Guid FriendshipId { get; init; }
}

public class BlockFriendshipCommandHandler(IFriendshipRepository friendshipRepository)
    : IRequestHandler<BlockFriendshipCommand, Result<Friendship, FriendshipExceptions>>
{
    public async Task<Result<Friendship, FriendshipExceptions>> Handle(BlockFriendshipCommand request, CancellationToken cancellationToken)
    {
        var fId = new FriendshipId(request.FriendshipId);
        var existing = await friendshipRepository.GetByIdWithTracking(fId, cancellationToken);

        return await existing.Match<Task<Result<Friendship, FriendshipExceptions>>>(
            async friendship => await Block(friendship, cancellationToken),
            () => Task.FromResult<Result<Friendship, FriendshipExceptions>>(new FriendshipNotFoundException(fId))
        );
    }

    private async Task<Result<Friendship, FriendshipExceptions>> Block(Friendship friendship, CancellationToken cancellationToken)
    {
        try
        {
            friendship.Block();
            return await friendshipRepository.Update(friendship, cancellationToken);
        }
        catch (Exception exception)
        {
            return new FriendshipUnknownException(friendship.Id, exception);
        }
    }
}