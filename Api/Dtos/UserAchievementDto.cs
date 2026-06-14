using Domain.UserAchievements;

namespace Api.Dtos;

public record UserAchievementDto(
    Guid Id,
    Guid UserId,
    Guid AchievementId,
    DateTime UnlockedAt)
{
    public static UserAchievementDto FromDomainModel(UserAchievement ua)
        => new(
            Id: ua.Id.Value,
            UserId: ua.UserId.Value,
            AchievementId: ua.AchievementId.Value,
            UnlockedAt: ua.UnlockedAt
        );
}

public record UnlockAchievementRequest(Guid AchievementId);