using Domain.Achievements;

namespace Application.Achievements.Exceptions;

public class AchievementExceptions(AchievementId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public AchievementId AchievementId { get; } = id;
}

public class AchievementNotFoundException(AchievementId id) 
    : AchievementExceptions(id, $"Achievement with id {id.Value} not found");

public class GameForAchievementNotFoundException(Guid gameId) 
    : AchievementExceptions(AchievementId.Empty(), $"Game with id {gameId} not found. Cannot create achievement.");

public class AchievementUnknownException(AchievementId id, Exception innerException) 
    : AchievementExceptions(id, "Unknown exception during achievement operation", innerException);