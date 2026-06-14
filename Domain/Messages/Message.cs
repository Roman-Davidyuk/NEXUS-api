using Domain.Chats;
using Domain.Users;

namespace Domain.Messages;

public class Message
{
    public MessageId Id { get; }
    public ChatId ChatId { get; private set; }
    public Chat? Chat { get; }
    public UserId UserId { get; private set; }
    public User? User { get; }
    public string Content { get; private set; }
    public DateTime SentAt { get; private set; }
    public bool IsEdited { get; private set; }

    private Message(MessageId id, ChatId chatId, UserId userId, string content)
    {
        Id = id;
        ChatId = chatId;
        UserId = userId;
        Content = content;
        SentAt = DateTime.UtcNow;
        IsEdited = false;
    }

    public static Message New(MessageId id, ChatId chatId, UserId userId, string content) =>
        new(id, chatId, userId, content);

    public void UpdateContent(string content)
    {
        Content = content;
        IsEdited = true;
    }
}