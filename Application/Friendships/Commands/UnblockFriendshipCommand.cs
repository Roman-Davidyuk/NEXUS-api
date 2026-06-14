using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Friendships.Exceptions;
using Domain.Friendships;
using MediatR;

namespace Application.Friendships.Commands;

public record UnblockFriendshipCommand : IRequest<Result<Friendship, FriendshipExceptions>>
{
    public required Guid FriendshipId { get; init; }
}

public class UnblockFriendshipCommandHandler(IFriendshipRepository friendshipRepository)
    : IRequestHandler<UnblockFriendshipCommand, Result<Friendship, FriendshipExceptions>>
{
    public async Task<Result<Friendship, FriendshipExceptions>> Handle(UnblockFriendshipCommand request, CancellationToken cancellationToken)
    {
        var fId = new FriendshipId(request.FriendshipId);
        var existing = await friendshipRepository.GetByIdWithTracking(fId, cancellationToken);

        return await existing.Match<Task<Result<Friendship, FriendshipExceptions>>>(
            async friendship => await Unblock(friendship, cancellationToken),
            () => Task.FromResult<Result<Friendship, FriendshipExceptions>>(new FriendshipNotFoundException(fId))
        );
    }

    private async Task<Result<Friendship, FriendshipExceptions>> Unblock(Friendship friendship, CancellationToken cancellationToken)
    {
        try
        {
            friendship.Unblock();
            return await friendshipRepository.Update(friendship, cancellationToken);
        }
        catch (Exception exception)
        {
            return new FriendshipUnknownException(friendship.Id, exception);
        }
    }
}