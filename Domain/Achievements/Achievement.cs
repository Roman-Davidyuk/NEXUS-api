using Domain.Games;
using Domain.UserAchievements;

namespace Domain.Achievements;

public class Achievement
{
    public AchievementId Id { get; }
    public GameId GameId { get; private set; }
    public Game? Game { get; }
    
    public string Title { get; private set; }
    public string Description { get; private set; }
    public string IconUrl { get; private set; }
    public bool IsHidden { get; private set; }
    public ICollection<UserAchievement> UserAchievements { get; } = [];

    private Achievement(AchievementId id, GameId gameId, string title, string description, string iconUrl, bool isHidden)
    {
        Id = id;
        GameId = gameId;
        Title = title;
        Description = description;
        IconUrl = iconUrl;
        IsHidden = isHidden;
    }

    public static Achievement New(AchievementId id, GameId gameId, string title, string description, string iconUrl, bool isHidden = false) =>
        new(id, gameId, title, description, iconUrl, isHidden);
}