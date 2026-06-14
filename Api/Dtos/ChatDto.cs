using Domain.Chats;

namespace Api.Dtos;

public record ChatDto(
    Guid Id,
    string ChatType,
    string? Name,
    DateTime CreatedAt)
{
    public static ChatDto FromDomainModel(Chat chat)
        => new(
            Id: chat.Id.Value,
            ChatType: chat.Type,
            Name: chat.Name,
            CreatedAt: chat.CreatedAt
        );
}

public record CreateChatRequest(string ChatType, string? Name);
public record UpdateChatRequest(string Name);