using Domain.ChatParticipants;

namespace Application.ChatParticipants.Exceptions;

public class ChatParticipantExceptions(ChatParticipantId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public ChatParticipantId ChatParticipantId { get; } = id;
}

public class ChatParticipantNotFoundException(ChatParticipantId id) 
    : ChatParticipantExceptions(id, $"Chat participant record with id {id.Value} not found");

public class UserAlreadyInChatException(Guid chatId, Guid userId) 
    : ChatParticipantExceptions(ChatParticipantId.Empty(), $"User {userId} is already a participant of chat {chatId}");

public class ChatParticipantUnknownException(ChatParticipantId id, Exception innerException) 
    : ChatParticipantExceptions(id, "Unknown exception during chat participant operation", innerException);