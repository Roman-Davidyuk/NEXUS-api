using Domain.Reviews;

namespace Application.Reviews.Exceptions;

public class ReviewExceptions(ReviewId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public ReviewId ReviewId { get; } = id;
}

public class ReviewNotFoundException(ReviewId id) 
    : ReviewExceptions(id, $"Review with id {id.Value} not found");

public class ReviewAlreadyExistsException(Guid userId, Guid gameId) 
    : ReviewExceptions(ReviewId.Empty(), $"User {userId} has already reviewed game {gameId}");

public class ReviewUnknownException(ReviewId id, Exception innerException) 
    : ReviewExceptions(id, "Unknown exception during review operation", innerException);