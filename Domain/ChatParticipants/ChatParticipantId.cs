namespace Domain.ChatParticipants;

public record ChatParticipantId(Guid Value)
{
    public static ChatParticipantId New() => new(Guid.NewGuid());
    public static ChatParticipantId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}