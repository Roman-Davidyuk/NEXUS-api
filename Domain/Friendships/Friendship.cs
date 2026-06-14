using Domain.Users;

namespace Domain.Friendships;

public class Friendship
{
    public FriendshipId Id { get; }

    public UserId RequesterId { get; private set; }
    public User? Requester { get; }

    public UserId AddresseeId { get; private set; }
    public User? Addressee { get; }

    public string Status { get; private set; } // 'Pending', 'Accepted', 'Blocked'
    public DateTime CreatedAt { get; private set; }
    public DateTime? RespondedAt { get; private set; }

    private Friendship(FriendshipId id, UserId requesterId, UserId addresseeId)
    {
        Id = id;
        RequesterId = requesterId;
        AddresseeId = addresseeId;
        Status = "Pending";
        CreatedAt = DateTime.UtcNow;
    }

    public static Friendship New(FriendshipId id, UserId requesterId, UserId addresseeId) =>
        new(id, requesterId, addresseeId);

    public void Accept()
    {
        Status = "Accepted";
        RespondedAt = DateTime.UtcNow;
    }

    public void Block()
    {
        Status = "Blocked";
        RespondedAt = DateTime.UtcNow;
    }

    public void Unblock()
    {
        Status = "Accepted";
        RespondedAt = DateTime.UtcNow;
    }
}