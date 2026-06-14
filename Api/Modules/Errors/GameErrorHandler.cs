using Application.Games.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class GameErrorHandler
{
    public static ObjectResult ToObjectResult(this GameExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            GameNotFoundException => StatusCodes.Status404NotFound,
            StudioForGameNotFoundException => StatusCodes.Status404NotFound,
            GameUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}