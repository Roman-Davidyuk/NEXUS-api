using Domain.UserAchievements;

namespace Application.UserAchievements.Exceptions;

public class UserAchievementExceptions(UserAchievementId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public UserAchievementId UserAchievementId { get; } = id;
}

public class UserAchievementNotFoundException(UserAchievementId id) 
    : UserAchievementExceptions(id, $"User achievement record with id {id.Value} not found");

public class AchievementAlreadyUnlockedException(Guid userId, Guid achievementId) 
    : UserAchievementExceptions(UserAchievementId.Empty(), $"User {userId} has already unlocked achievement {achievementId}");

public class UserAchievementUnknownException(UserAchievementId id, Exception innerException) 
    : UserAchievementExceptions(id, "Unknown exception during user achievement operation", innerException);