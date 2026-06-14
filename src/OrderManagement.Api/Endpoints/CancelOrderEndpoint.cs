using Microsoft.AspNetCore.Mvc;
using Wolverine;
using Wolverine.Http;

namespace OrderManagement.Api.Endpoints;

public static class CancelOrderEndpoint
{
    [WolverinePost("/api/orders/{orderId}/cancel")]
    public static async Task<IResult> Post(
        [FromRoute] Guid orderId,
        CancelOrderRequest request,
        IMessageBus bus)
    {
        await bus.InvokeAsync(new CancelOrder(orderId, request.Reason));
        return Results.Accepted();
    }
}

public record CancelOrderRequest(string Reason);
