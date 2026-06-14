using Application.Common;
using Application.Common.Interfaces.Repositories;
using Application.Friendships.Exceptions;
using Domain.Friendships;
using MediatR;

namespace Application.Friendships.Commands;

public record RemoveFriendshipCommand : IRequest<Result<Friendship, FriendshipExceptions>>
{
    public required Guid FriendshipId { get; init; }
}

public class RemoveFriendshipCommandHandler(IFriendshipRepository friendshipRepository)
    : IRequestHandler<RemoveFriendshipCommand, Result<Friendship, FriendshipExceptions>>
{
    public async Task<Result<Friendship, FriendshipExceptions>> Handle(RemoveFriendshipCommand request, CancellationToken cancellationToken)
    {
        var fId = new FriendshipId(request.FriendshipId);
        var existing = await friendshipRepository.GetByIdWithTracking(fId, cancellationToken);

        return await existing.Match<Task<Result<Friendship, FriendshipExceptions>>>(
            async friendship => await DeleteEntity(friendship, cancellationToken),
            () => Task.FromResult<Result<Friendship, FriendshipExceptions>>(new FriendshipNotFoundException(fId))
        );
    }

    private async Task<Result<Friendship, FriendshipExceptions>> DeleteEntity(Friendship friendship, CancellationToken cancellationToken)
    {
        try
        {
            return await friendshipRepository.Delete(friendship, cancellationToken);
        }
        catch (Exception exception)
        {
            return new FriendshipUnknownException(friendship.Id, exception);
        }
    }
}