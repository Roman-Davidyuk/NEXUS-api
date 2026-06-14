using Application.Messages.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class MessageErrorHandler
{
    public static ObjectResult ToObjectResult(this MessageExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            MessageNotFoundException => StatusCodes.Status404NotFound,
            ChatForMessageNotFoundException => StatusCodes.Status404NotFound,
            MessageUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}