using Domain.Tags;

namespace Application.Tags.Exceptions;

public class TagExceptions(TagId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public TagId TagId { get; } = id;
}

public class TagNotFoundException(TagId id) 
    : TagExceptions(id, $"Tag with id {id.Value} not found");

public class TagAlreadyExistsException(string name) 
    : TagExceptions(TagId.Empty(), $"Tag with name '{name}' already exists");

public class TagUnknownException(TagId id, Exception innerException) 
    : TagExceptions(id, "Unknown exception during tag operation", innerException);