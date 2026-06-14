using Domain.Users;

namespace Domain.UserProfiles;

public class UserProfile
{
    public UserProfileId Id { get; }
    public UserId UserId { get; private set; }
    public User? User { get; }
    public string DisplayName { get; private set; }
    public string Bio { get; private set; }
    public string AvatarUrl { get; private set; }
    public string BackgroundUrl { get; private set; }

    private UserProfile(UserProfileId id, UserId userId, string displayName, string bio, string avatarUrl,
        string backgroundUrl)
    {
        Id = id;
        UserId = userId;
        DisplayName = displayName;
        Bio = bio;
        AvatarUrl = avatarUrl;
        BackgroundUrl = backgroundUrl;
    }

    public static UserProfile New(UserProfileId id, UserId userId, string displayName, string bio, string avatarUrl,
        string backgroundUrl) =>
        new(id, userId, displayName, bio, avatarUrl, backgroundUrl);

    public void UpdateDetails(string displayName, string bio, string avatarUrl, string backgroundUrl)
    {
        DisplayName = displayName;
        Bio = bio;
        AvatarUrl = avatarUrl;
        BackgroundUrl = backgroundUrl;
    }
}