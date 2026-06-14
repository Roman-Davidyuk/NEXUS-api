using Application.SystemRequirements.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class SystemRequirementErrorHandler
{
    public static ObjectResult ToObjectResult(this SystemRequirementExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            SystemRequirementNotFoundException => StatusCodes.Status404NotFound,
            GameForRequirementNotFoundException => StatusCodes.Status404NotFound,
            SystemRequirementUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}