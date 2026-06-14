using Domain.Chats;

namespace Application.Chats.Exceptions;

public class ChatExceptions(ChatId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public ChatId ChatId { get; } = id;
}

public class ChatNotFoundException(ChatId id) 
    : ChatExceptions(id, $"Chat with id {id.Value} not found");

public class InvalidChatTypeException(string type) 
    : ChatExceptions(ChatId.Empty(), $"Chat type '{type}' is invalid. Allowed: Direct, Group.");

public class ChatUnknownException(ChatId id, Exception innerException) 
    : ChatExceptions(id, "Unknown exception during chat operation", innerException);