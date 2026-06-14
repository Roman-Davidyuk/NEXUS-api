using Domain.Games;
using Domain.Studios;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface IGameQueries
{
    Task<IReadOnlyList<Game>> GetAll(CancellationToken cancellationToken);
    Task<Option<Game>> GetById(GameId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Game>> SearchByTitle(string title, CancellationToken cancellationToken);
    Task<IReadOnlyList<Game>> GetByDeveloperId(StudioId developerId, CancellationToken cancellationToken);
    Task<Option<Game>> GetSummaryById(GameId id, CancellationToken cancellationToken);
}