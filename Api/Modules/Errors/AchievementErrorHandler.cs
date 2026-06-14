using Application.Achievements.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class AchievementErrorHandler
{
    public static ObjectResult ToObjectResult(this AchievementExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            AchievementNotFoundException => StatusCodes.Status404NotFound,
            GameForAchievementNotFoundException => StatusCodes.Status404NotFound,
            AchievementUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}