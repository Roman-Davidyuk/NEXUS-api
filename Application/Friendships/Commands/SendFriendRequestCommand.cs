using Application.Common;
using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Friendships.Exceptions;
using Domain.Friendships;
using Domain.Users;
using MediatR;

namespace Application.Friendships.Commands;

public record SendFriendRequestCommand : IRequest<Result<Friendship, FriendshipExceptions>>
{
    public required Guid RequesterId { get; init; }
    public required Guid AddresseeId { get; init; }
}

public class SendFriendRequestCommandHandler(IFriendshipRepository friendshipRepository, IFriendshipQueries friendshipQueries)
    : IRequestHandler<SendFriendRequestCommand, Result<Friendship, FriendshipExceptions>>
{
    public async Task<Result<Friendship, FriendshipExceptions>> Handle(SendFriendRequestCommand request, CancellationToken cancellationToken)
    {
        if (request.RequesterId == request.AddresseeId)
            return new CannotFriendSelfException();

        var rId = new UserId(request.RequesterId);
        var aId = new UserId(request.AddresseeId);

        var existingRelation = await friendshipQueries.GetBetweenUsers(rId, aId, cancellationToken);
        
        return await existingRelation.Match<Task<Result<Friendship, FriendshipExceptions>>>(
            f => Task.FromResult<Result<Friendship, FriendshipExceptions>>(new FriendshipAlreadyExistsException(request.RequesterId, request.AddresseeId)),
            async () => await CreateRequest(rId, aId, cancellationToken)
        );
    }

    private async Task<Result<Friendship, FriendshipExceptions>> CreateRequest(UserId requesterId, UserId addresseeId, CancellationToken cancellationToken)
    {
        try
        {
            var entity = Friendship.New(FriendshipId.New(), requesterId, addresseeId);
            return await friendshipRepository.Add(entity, cancellationToken);
        }
        catch (Exception exception)
        {
            return new FriendshipUnknownException(FriendshipId.Empty(), exception);
        }
    }
}