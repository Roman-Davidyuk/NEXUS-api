using Domain.Games;
using Domain.Libraries;
using Domain.Users;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface ILibraryItemQueries
{
    Task<IReadOnlyList<LibraryItem>> GetAll(CancellationToken cancellationToken);
    Task<Option<LibraryItem>> GetById(LibraryItemId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<LibraryItem>> GetByUserId(UserId userId, CancellationToken cancellationToken);
    Task<Option<LibraryItem>> GetUserGame(UserId userId, GameId gameId, CancellationToken cancellationToken);
    Task<Option<LibraryItem>> GetByUserAndGameId(UserId userId, GameId gameId, CancellationToken cancellationToken);
}