using Microsoft.AspNetCore.Mvc;
using Wolverine;
using Wolverine.Http;

namespace OrderManagement.Api.Endpoints;

public static class ValidateOrderEndpoint
{
    [WolverinePost("/api/orders/{orderId}/validate")]
    public static async Task<IResult> Post([FromRoute] Guid orderId, IMessageBus bus)
    {
        await bus.InvokeAsync(new ValidateOrder(orderId));
        return Results.Accepted();
    }
}
