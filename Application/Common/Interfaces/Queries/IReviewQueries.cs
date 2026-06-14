using Domain.Games;
using Domain.Reviews;
using Domain.Users;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface IReviewQueries
{
    Task<IReadOnlyList<Review>> GetAll(CancellationToken cancellationToken);
    Task<Option<Review>> GetById(ReviewId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Review>> GetByGameId(GameId gameId, CancellationToken cancellationToken);
    Task<IReadOnlyList<Review>> GetByUserId(UserId userId, CancellationToken cancellationToken);
    Task<Option<Review>> GetByUserAndGameId(UserId userId, GameId gameId, CancellationToken cancellationToken);
}