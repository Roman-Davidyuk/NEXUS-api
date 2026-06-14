using Application.UserProfiles.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class UserProfileErrorHandler
{
    public static ObjectResult ToObjectResult(this UserProfileExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            UserProfileNotFoundException => StatusCodes.Status404NotFound,
            UserProfileNotFoundByUserIdException => StatusCodes.Status404NotFound,
            UserProfileUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}