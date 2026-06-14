namespace Domain.Friendships;

public record FriendshipId(Guid Value)
{
    public static FriendshipId New() => new(Guid.NewGuid());
    public static FriendshipId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}