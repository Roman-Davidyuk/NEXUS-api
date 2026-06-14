using Domain.Libraries;

namespace Application.LibraryItems.Exceptions;

public class LibraryItemExceptions(LibraryItemId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public LibraryItemId LibraryItemId { get; } = id;
}

public class LibraryItemNotFoundException(LibraryItemId id) 
    : LibraryItemExceptions(id, $"Library item with id {id.Value} not found");

public class GameAlreadyInLibraryException(Guid userId, Guid gameId) 
    : LibraryItemExceptions(LibraryItemId.Empty(), $"User {userId} already owns game {gameId}");

public class LibraryItemUnknownException(LibraryItemId id, Exception innerException) 
    : LibraryItemExceptions(id, "Unknown exception during library item operation", innerException);