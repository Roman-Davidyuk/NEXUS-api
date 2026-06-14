using Application.GameTags.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class GameTagErrorHandler
{
    public static ObjectResult ToObjectResult(this GameTagExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            GameTagNotFoundException => StatusCodes.Status404NotFound,
            GameOrTagNotFoundException => StatusCodes.Status404NotFound,
            GameTagUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}