using Domain.Users;
using Domain.Achievements;

namespace Domain.UserAchievements;

public class UserAchievement
{
    public UserAchievementId Id { get; }
    
    public UserId UserId { get; private set; }
    public User? User { get; }
    
    public AchievementId AchievementId { get; private set; }
    public Achievement? Achievement { get; }
    
    public DateTime UnlockedAt { get; private set; }

    private UserAchievement(UserAchievementId id, UserId userId, AchievementId achievementId)
    {
        Id = id;
        UserId = userId;
        AchievementId = achievementId;
        UnlockedAt = DateTime.UtcNow;
    }

    public static UserAchievement New(UserAchievementId id, UserId userId, AchievementId achievementId) =>
        new(id, userId, achievementId);
}