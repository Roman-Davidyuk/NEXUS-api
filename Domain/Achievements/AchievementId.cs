namespace Domain.Achievements;

public record AchievementId(Guid Value)
{
    public static AchievementId New() => new(Guid.NewGuid());
    public static AchievementId Empty() => new(Guid.Empty);
    public override string ToString() => Value.ToString();
}