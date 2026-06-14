using Domain.Friendships;

namespace Api.Dtos;

public record FriendshipDto(
    Guid Id,
    Guid RequesterId,
    Guid AddresseeId,
    string Status,
    DateTime CreatedAt,
    DateTime? RespondedAt)
{
    public static FriendshipDto FromDomainModel(Friendship friendship)
        => new(
            Id: friendship.Id.Value,
            RequesterId: friendship.RequesterId.Value,
            AddresseeId: friendship.AddresseeId.Value,
            Status: friendship.Status,
            CreatedAt: friendship.CreatedAt,
            RespondedAt: friendship.RespondedAt
        );
}

public record SendFriendRequestRequest(Guid AddresseeId);