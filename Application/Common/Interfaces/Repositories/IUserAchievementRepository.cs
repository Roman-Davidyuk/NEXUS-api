using Domain.UserAchievements;
using Optional;

namespace Application.Common.Interfaces.Repositories;

public interface IUserAchievementRepository
{
    Task<Option<UserAchievement>> GetByIdWithTracking(UserAchievementId id, CancellationToken cancellationToken);
    Task<UserAchievement> Add(UserAchievement userAchievement, CancellationToken cancellationToken);
    Task<UserAchievement> Delete(UserAchievement userAchievement, CancellationToken cancellationToken);
}