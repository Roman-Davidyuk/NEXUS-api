using Domain.Games;
using Domain.GameTags;
using Domain.Tags;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface IGameTagQueries
{
    Task<IReadOnlyList<GameTag>> GetAll(CancellationToken cancellationToken);
    Task<Option<GameTag>> GetById(GameTagId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<GameTag>> GetByGameId(GameId gameId, CancellationToken cancellationToken);
    Task<IReadOnlyList<GameTag>> GetByTagId(TagId tagId, CancellationToken cancellationToken);
}