using Application.Medias.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class MediaErrorHandler
{
    public static ObjectResult ToObjectResult(this MediaExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            MediaNotFoundException => StatusCodes.Status404NotFound,
            GameForMediaNotFoundException => StatusCodes.Status404NotFound,
            MediaUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}