using Domain.Libraries;

namespace Api.Dtos;

public record LibraryItemDto(
    Guid Id,
    Guid UserId,
    Guid GameId,
    int PlaytimeMinutes,
    DateTime? LastPlayedAt,
    DateTime AcquiredAt)
{
    public static LibraryItemDto FromDomainModel(LibraryItem item)
        => new(
            Id: item.Id.Value,
            UserId: item.UserId.Value,
            GameId: item.GameId.Value,
            PlaytimeMinutes: item.PlaytimeMinutes,
            LastPlayedAt: item.LastPlayedAt,
            AcquiredAt: item.AcquiredAt
        );
}

public record AddGameToLibraryRequest(Guid GameId);
public record UpdatePlaytimeRequest(int AddedMinutes);