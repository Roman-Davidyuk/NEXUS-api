using Domain.Achievements;
using Microsoft.AspNetCore.Http;

namespace Api.Dtos;

public record AchievementDto(
    Guid Id,
    Guid GameId,
    string Title,
    string Description,
    string IconUrl,
    bool IsHidden)
{
    public static AchievementDto FromDomainModel(Achievement achievement)
        => new(
            Id: achievement.Id.Value,
            GameId: achievement.GameId.Value,
            Title: achievement.Title,
            Description: achievement.Description,
            IconUrl: achievement.IconUrl,
            IsHidden: achievement.IsHidden
        );
}

public record CreateAchievementRequest(
    Guid GameId,
    string Title,
    string Description,
    bool IsHidden,
    IFormFile? IconFile 
);

public record UploadAchievementIconRequest(IFormFile IconFile);

public record UpdateAchievementRequest(
    string Title,
    string Description,
    bool IsHidden
);