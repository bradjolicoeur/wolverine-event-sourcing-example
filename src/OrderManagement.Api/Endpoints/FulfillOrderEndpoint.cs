using Microsoft.AspNetCore.Mvc;
using Wolverine;
using Wolverine.Http;

namespace OrderManagement.Api.Endpoints;

public static class FulfillOrderEndpoint
{
    [WolverinePost("/api/orders/{orderId}/fulfill")]
    public static async Task<IResult> Post(
        [FromRoute] Guid orderId,
        FulfillOrderRequest request,
        IMessageBus bus)
    {
        await bus.InvokeAsync(new FulfillOrder(orderId, request.TrackingNumber));
        return Results.Accepted();
    }
}

public record FulfillOrderRequest(string TrackingNumber);
