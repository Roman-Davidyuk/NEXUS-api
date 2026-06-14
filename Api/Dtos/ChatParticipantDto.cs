using Domain.ChatParticipants;

namespace Api.Dtos;

public record ChatParticipantDto(
    Guid Id,
    Guid ChatId,
    Guid UserId,
    DateTime JoinedAt,
    Guid? LastReadMessageId)
{
    public static ChatParticipantDto FromDomainModel(ChatParticipant p)
        => new(
            Id: p.Id.Value,
            ChatId: p.ChatId.Value,
            UserId: p.UserId.Value,
            JoinedAt: p.JoinedAt,
            LastReadMessageId: p.LastReadMessageId?.Value
        );
}

public record AddParticipantRequest(Guid UserId);
public record UpdateLastReadMessageRequest(Guid LastReadMessageId);