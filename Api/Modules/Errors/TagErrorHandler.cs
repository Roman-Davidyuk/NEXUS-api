using Application.Tags.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class TagErrorHandler
{
    public static ObjectResult ToObjectResult(this TagExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            TagAlreadyExistsException => StatusCodes.Status409Conflict,
            TagNotFoundException => StatusCodes.Status404NotFound,
            TagUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}