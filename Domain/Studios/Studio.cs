using Domain.Games;
using Domain.Users;

namespace Domain.Studios;

public class Studio
{
    public StudioId Id { get; }
    public UserId UserId { get; private set; }
    public User? User { get; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    
    public ICollection<Game> DevelopedGames { get; } = [];
    public ICollection<Game> PublishedGames { get; } = [];

    private Studio(StudioId id, UserId userId, string title, string description)
    {
        Id = id;
        UserId = userId;
        Title = title;
        Description = description;
        CreatedAt = DateTime.UtcNow;
    }

    public static Studio New(StudioId id, UserId userId, string title, string description) =>
        new(id, userId, title, description);

    public void UpdateDetails(string title, string description)
    {
        Title = title;
        Description = description;
    }
}