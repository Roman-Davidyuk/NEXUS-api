using Domain.Users;
using Domain.Games;

namespace Domain.Reviews;

public class Review
{
    public ReviewId Id { get; }
    public UserId UserId { get; private set; }
    public User? User { get; }
    
    public GameId GameId { get; private set; }
    public Game? Game { get; }
    
    public string Content { get; private set; }
    public bool IsRecommended { get; private set; }
    
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Review(ReviewId id, UserId userId, GameId gameId, string content, bool isRecommended)
    {
        Id = id;
        UserId = userId;
        GameId = gameId;
        Content = content;
        IsRecommended = isRecommended;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public static Review New(ReviewId id, UserId userId, GameId gameId, string content, bool isRecommended) =>
        new(id, userId, gameId, content, isRecommended);

    public void UpdateDetails(string content, bool isRecommended)
    {
        Content = content;
        IsRecommended = isRecommended;
        UpdatedAt = DateTime.UtcNow;
    }
}