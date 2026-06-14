using Domain.Achievements;
using Domain.Games;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface IAchievementQueries
{
    Task<IReadOnlyList<Achievement>> GetAll(CancellationToken cancellationToken);
    Task<Option<Achievement>> GetById(AchievementId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Achievement>> GetByGameId(GameId gameId, CancellationToken cancellationToken);
    Task<Option<Achievement>> GetSummaryById(AchievementId id, CancellationToken cancellationToken);
}