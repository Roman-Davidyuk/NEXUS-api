using Application.Orders.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class OrderErrorHandler
{
    public static ObjectResult ToObjectResult(this OrderExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            OrderNotFoundException => StatusCodes.Status404NotFound,
            UserForOrderNotFoundException => StatusCodes.Status404NotFound,
            GameForOrderNotFoundException => StatusCodes.Status404NotFound,
            InvalidOrderStatusException => StatusCodes.Status400BadRequest,
            OrderUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}