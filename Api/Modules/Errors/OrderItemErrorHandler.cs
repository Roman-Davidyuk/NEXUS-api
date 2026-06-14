using Application.OrderItems.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Api.Modules.Errors;

public static class OrderItemErrorHandler
{
    public static ObjectResult ToObjectResult(this OrderItemExceptions exception) => new ObjectResult(exception.Message)
    {
        StatusCode = exception switch
        {
            OrderItemNotFoundException => StatusCodes.Status404NotFound,
            OrderItemUnknownException => StatusCodes.Status500InternalServerError,
            _ => throw new NotImplementedException("Unexpected exception.")
        }
    };
}