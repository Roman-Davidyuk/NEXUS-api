using Domain.Friendships;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface IFriendshipRepository
{
    Task<Option<Friendship>> GetByIdWithTracking(FriendshipId id, CancellationToken cancellationToken);
    Task<Friendship> Add(Friendship friendship, CancellationToken cancellationToken);
    Task<Friendship> Update(Friendship friendship, CancellationToken cancellationToken);
    Task<Friendship> Delete(Friendship friendship, CancellationToken cancellationToken);
}