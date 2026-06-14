using Domain.Friendships;

namespace Application.Friendships.Exceptions;

public class FriendshipExceptions(FriendshipId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public FriendshipId FriendshipId { get; } = id;
}

public class FriendshipNotFoundException(FriendshipId id) 
    : FriendshipExceptions(id, $"Friendship record with id {id.Value} not found");

public class FriendshipAlreadyExistsException(Guid rId, Guid aId) 
    : FriendshipExceptions(FriendshipId.Empty(), $"Friendship relation between {rId} and {aId} already exists");

public class CannotFriendSelfException() 
    : FriendshipExceptions(FriendshipId.Empty(), "You cannot send a friend request to yourself");

public class FriendshipUnknownException(FriendshipId id, Exception innerException) 
    : FriendshipExceptions(id, "Unknown exception during friendship operation", innerException);