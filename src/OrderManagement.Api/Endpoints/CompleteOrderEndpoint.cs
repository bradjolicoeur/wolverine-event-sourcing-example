using Microsoft.AspNetCore.Mvc;
using Wolverine;
using Wolverine.Http;

namespace OrderManagement.Api.Endpoints;

public static class CompleteOrderEndpoint
{
    [WolverinePost("/api/orders/{orderId}/complete")]
    public static async Task<IResult> Post([FromRoute] Guid orderId, IMessageBus bus)
    {
        await bus.InvokeAsync(new CompleteOrder(orderId));
        return Results.Accepted();
    }
}
