using Application.UserAchievements.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class UserAchievementErrorHandler
{
    public static ObjectResult ToObjectResult(this UserAchievementExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            UserAchievementNotFoundException => StatusCodes.Status404NotFound,
            AchievementAlreadyUnlockedException => StatusCodes.Status409Conflict,
            UserAchievementUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}