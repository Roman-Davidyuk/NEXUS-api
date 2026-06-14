using Domain.Messages;

namespace Api.Dtos;

public record MessageDto(
    Guid Id,
    Guid ChatId,
    Guid SenderId,
    string Content,
    DateTime SentAt,
    bool IsEdited)
{
    public static MessageDto FromDomainModel(Message message)
        => new(
            Id: message.Id.Value,
            ChatId: message.ChatId.Value,
            SenderId: message.UserId.Value,
            Content: message.Content,
            SentAt: message.SentAt,
            IsEdited: message.IsEdited
        );
}

public record SendMessageRequest(Guid SenderId, string Content);
public record EditMessageRequest(string NewContent);