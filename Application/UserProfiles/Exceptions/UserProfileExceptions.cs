using Domain.UserProfiles;

namespace Application.UserProfiles.Exceptions;

public class UserProfileExceptions(UserProfileId id, string message, Exception? innerException = null)
    : Exception(message, innerException)
{
    public UserProfileId UserProfileId { get; } = id;
}

public class UserProfileNotFoundException(UserProfileId id) 
    : UserProfileExceptions(id, $"User profile with id {id.Value} not found");

public class UserProfileNotFoundByUserIdException(Guid userId) 
    : UserProfileExceptions(UserProfileId.Empty(), $"User profile for user id {userId} not found");

public class UserProfileUnknownException(UserProfileId id, Exception innerException) 
    : UserProfileExceptions(id, "Unknown exception during user profile operation", innerException);
    
public class UserProfileAlreadyExistsException(Guid userId) 
    : UserProfileExceptions(UserProfileId.Empty(), $"Profile for user with id {userId} already exists");