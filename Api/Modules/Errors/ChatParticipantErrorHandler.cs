using Application.ChatParticipants.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class ChatParticipantErrorHandler
{
    public static ObjectResult ToObjectResult(this ChatParticipantExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            ChatParticipantNotFoundException => StatusCodes.Status404NotFound,
            UserAlreadyInChatException => StatusCodes.Status409Conflict,
            ChatParticipantUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}