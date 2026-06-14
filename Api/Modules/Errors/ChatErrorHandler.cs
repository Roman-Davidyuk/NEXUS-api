using Application.Chats.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class ChatErrorHandler
{
    public static ObjectResult ToObjectResult(this ChatExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            ChatNotFoundException => StatusCodes.Status404NotFound,
            InvalidChatTypeException => StatusCodes.Status400BadRequest,
            ChatUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}