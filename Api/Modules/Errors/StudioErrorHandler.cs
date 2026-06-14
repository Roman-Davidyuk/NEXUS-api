using Application.Studios.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class StudioErrorHandler
{
    public static ObjectResult ToObjectResult(this StudioExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            StudioNotFoundException => StatusCodes.Status404NotFound,
            StudioUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}