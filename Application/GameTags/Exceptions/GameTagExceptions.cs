using Domain.GameTags;

namespace Application.GameTags.Exceptions;

public class GameTagExceptions(GameTagId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public GameTagId GameTagId { get; } = id;
}

public class GameTagNotFoundException(Guid gameId, Guid tagId) 
    : GameTagExceptions(GameTagId.Empty(), $"Link between game {gameId} and tag {tagId} not found");

public class GameOrTagNotFoundException(string message) 
    : GameTagExceptions(GameTagId.Empty(), message);

public class GameTagUnknownException(GameTagId id, Exception innerException) 
    : GameTagExceptions(id, "Unknown exception during game tag operation", innerException);