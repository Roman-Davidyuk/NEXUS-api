using Domain.ChatParticipants;
using Domain.Messages;

namespace Domain.Chats;

public class Chat
{
    public ChatId Id { get; }
    public string Type { get; private set; }
    public string? Name { get; private set; } 
    
    public DateTime CreatedAt { get; }
    public ICollection<Message> Messages { get; } = [];
    public ICollection<ChatParticipant> Participants { get; } = [];
    
    private Chat(ChatId id, string type, string? name)
    {
        Id = id;
        Type = type;
        Name = name;
        CreatedAt = DateTime.UtcNow;
    }
    
    public static Chat New(ChatId id, string type, string? name = null) => 
        new(id, type, name);

    public void UpdateType(string type)
    {
        Type = type;
    }
    
    public void UpdateName(string name)
    {
        Name = name;
    }
}