using Application.Friendships.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class FriendshipErrorHandler
{
    public static ObjectResult ToObjectResult(this FriendshipExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            FriendshipNotFoundException => StatusCodes.Status404NotFound,
            FriendshipAlreadyExistsException => StatusCodes.Status409Conflict,
            CannotFriendSelfException => StatusCodes.Status400BadRequest,
            FriendshipUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}