using Domain.Chats;
using Domain.Users;
using Domain.Messages;

namespace Domain.ChatParticipants;

public class ChatParticipant
{
    public ChatParticipantId Id { get; }
    public ChatId ChatId { get; private set; }
    public Chat? Chat { get; }
    public UserId UserId { get; private set; }
    public User? User { get; }
    public DateTime JoinedAt { get; private set; }
    public MessageId? LastReadMessageId { get; private set; }
    public Message? LastReadMessage { get; }

    private ChatParticipant(ChatParticipantId id, ChatId chatId, UserId userId)
    {
        Id = id;
        ChatId = chatId;
        UserId = userId;
        JoinedAt = DateTime.UtcNow;
        LastReadMessageId = null;
    }

    public static ChatParticipant New(ChatParticipantId id, ChatId chatId, UserId userId) =>
        new(id, chatId, userId);

    public void UpdateLastReadMessage(MessageId messageId)
    {
        LastReadMessageId = messageId;
    }
}