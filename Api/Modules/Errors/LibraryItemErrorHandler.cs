using Application.LibraryItems.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class LibraryItemErrorHandler
{
    public static ObjectResult ToObjectResult(this LibraryItemExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            LibraryItemNotFoundException => StatusCodes.Status404NotFound,
            GameAlreadyInLibraryException => StatusCodes.Status409Conflict,
            LibraryItemUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}