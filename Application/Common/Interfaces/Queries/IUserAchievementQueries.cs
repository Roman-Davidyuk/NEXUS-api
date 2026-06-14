using Domain.Achievements;
using Domain.UserAchievements;
using Domain.Users;
using Optional;

namespace Application.Common.Interfaces.Queries;

public interface IUserAchievementQueries
{
    Task<IReadOnlyList<UserAchievement>> GetAll(CancellationToken cancellationToken);
    Task<Option<UserAchievement>> GetById(UserAchievementId id, CancellationToken cancellationToken);
    Task<IReadOnlyList<UserAchievement>> GetByUserId(UserId userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<UserAchievement>> GetByAchievementId(AchievementId achievementId, CancellationToken cancellationToken);
    Task<Option<UserAchievement>> GetByUserAndAchievementId(UserId userId, AchievementId achievementId, CancellationToken cancellationToken);
}