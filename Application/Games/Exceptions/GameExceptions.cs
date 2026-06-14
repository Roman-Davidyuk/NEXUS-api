using Domain.Games;

namespace Application.Games.Exceptions;

public class GameExceptions(GameId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public GameId GameId { get; } = id;
}

public class GameNotFoundException(GameId id) 
    : GameExceptions(id, $"Game with id {id.Value} not found");

public class StudioForGameNotFoundException(Guid studioId) 
    : GameExceptions(GameId.Empty(), $"Studio with id {studioId} not found. Cannot associate with game.");

public class GameUnknownException(GameId id, Exception innerException) 
    : GameExceptions(id, "Unknown exception during game operation", innerException);