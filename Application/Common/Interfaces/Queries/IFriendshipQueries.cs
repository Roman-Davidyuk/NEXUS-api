using Domain.Friendships;
using Domain.Users;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface IFriendshipQueries
{
    Task<IReadOnlyList<Friendship>> GetAll(CancellationToken cancellationToken);
    Task<Option<Friendship>> GetById(FriendshipId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Friendship>> GetByUserId(UserId userId, CancellationToken cancellationToken);
    Task<Option<Friendship>> GetBetweenUsers(UserId userId1, UserId userId2, CancellationToken cancellationToken);
}