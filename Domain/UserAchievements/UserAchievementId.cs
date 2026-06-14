namespace Domain.UserAchievements;

public record UserAchievementId(Guid Value)
{
    public static UserAchievementId New() => new(Guid.NewGuid());
    public static UserAchievementId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}