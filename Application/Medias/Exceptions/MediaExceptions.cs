using Domain.Medias;

namespace Application.Medias.Exceptions;

public class MediaExceptions(MediaId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public MediaId MediaId { get; } = id;
}

public class MediaNotFoundException(MediaId id) 
    : MediaExceptions(id, $"Media file with id {id.Value} not found");

public class GameForMediaNotFoundException(Guid gameId) 
    : MediaExceptions(MediaId.Empty(), $"Game with id {gameId} not found. Cannot add media items.");

public class MediaUnknownException(MediaId id, Exception innerException) 
    : MediaExceptions(id, "Unknown exception during media file operation", innerException);