using Domain.Messages;

namespace Application.Messages.Exceptions;

public class MessageExceptions(MessageId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public MessageId MessageId { get; } = id;
}

public class MessageNotFoundException(MessageId id) 
    : MessageExceptions(id, $"Message with id {id.Value} not found");

public class ChatForMessageNotFoundException(Guid chatId) 
    : MessageExceptions(MessageId.Empty(), $"Chat with id {chatId} not found. Cannot send message.");

public class MessageUnknownException(MessageId id, Exception innerException) 
    : MessageExceptions(id, "Unknown exception during message operation", innerException);