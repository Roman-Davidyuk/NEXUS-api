using Domain.Users;
using Domain.Games;

namespace Domain.Libraries;

public class LibraryItem
{
    public LibraryItemId Id { get; }
    public UserId UserId { get; private set; }
    public User? User { get; }
    
    public GameId GameId { get; private set; }
    public Game? Game { get; }
    
    public DateTime AcquiredAt { get; private set; }
    public int PlaytimeMinutes { get; private set; } 
    public DateTime? LastPlayedAt { get; private set; }

    private LibraryItem(LibraryItemId id, UserId userId, GameId gameId)
    {
        Id = id;
        UserId = userId;
        GameId = gameId;
        AcquiredAt = DateTime.UtcNow;
        PlaytimeMinutes = 0;
    }

    public static LibraryItem New(LibraryItemId id, UserId userId, GameId gameId) =>
        new(id, userId, gameId);

    public void AddPlaytime(int minutes)
    {
        PlaytimeMinutes += minutes;
        LastPlayedAt = DateTime.UtcNow;
    }
}