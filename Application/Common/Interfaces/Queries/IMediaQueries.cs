using Domain.Games;
using Domain.Medias;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface IMediaQueries
{
    Task<IReadOnlyList<Media>> GetAll(CancellationToken cancellationToken);
    Task<Option<Media>> GetById(MediaId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<Media>> GetByGameId(GameId gameId, CancellationToken cancellationToken);
}