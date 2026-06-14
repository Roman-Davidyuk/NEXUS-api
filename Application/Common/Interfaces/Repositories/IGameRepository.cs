using Domain.Games;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface IGameRepository
{
    Task<Option<Game>> GetByIdWithTracking(GameId id, CancellationToken cancellationToken);
    Task<Game> Add(Game game, CancellationToken cancellationToken);
    Task<Game> Update(Game game, CancellationToken cancellationToken);
    Task<Game> Delete(Game game, CancellationToken cancellationToken);
}