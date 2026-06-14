using Domain.Studios;

namespace Application.Studios.Exceptions;

public class StudioExceptions(StudioId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public StudioId StudioId { get; } = id;
}

public class StudioNotFoundException(StudioId id) 
    : StudioExceptions(id, $"Studio with id {id.Value} not found");

public class StudioUnknownException(StudioId id, Exception innerException) 
    : StudioExceptions(id, "Unknown exception during studio operation", innerException);