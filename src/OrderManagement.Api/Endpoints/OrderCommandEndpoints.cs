using Microsoft.AspNetCore.Mvc;
using Wolverine;
using Wolverine.Http;

namespace OrderManagement.Api.Endpoints;

/// <summary>
/// HTTP endpoints for order state transitions.
/// Each endpoint invokes the corresponding command synchronously via Wolverine —
/// the aggregate handler runs, the event is appended, and the response returns
/// after the transaction commits.
/// </summary>
public static class OrderCommandEndpoints
{
    [WolverinePost("/api/orders/{orderId}/validate")]
    public static async Task<IResult> Validate([FromRoute] Guid orderId, IMessageBus bus)
    {
        await bus.InvokeAsync(new ValidateOrder(orderId));
        return Results.Accepted();
    }

    [WolverinePost("/api/orders/{orderId}/fulfill")]
    public static async Task<IResult> Fulfill(
        [FromRoute] Guid orderId,
        FulfillOrderRequest request,
        IMessageBus bus)
    {
        await bus.InvokeAsync(new FulfillOrder(orderId, request.TrackingNumber));
        return Results.Accepted();
    }

    [WolverinePost("/api/orders/{orderId}/complete")]
    public static async Task<IResult> Complete([FromRoute] Guid orderId, IMessageBus bus)
    {
        await bus.InvokeAsync(new CompleteOrder(orderId));
        return Results.Accepted();
    }

    [WolverinePost("/api/orders/{orderId}/cancel")]
    public static async Task<IResult> Cancel(
        [FromRoute] Guid orderId,
        CancelOrderRequest request,
        IMessageBus bus)
    {
        await bus.InvokeAsync(new CancelOrder(orderId, request.Reason));
        return Results.Accepted();
    }
}

public record FulfillOrderRequest(string TrackingNumber);
public record CancelOrderRequest(string Reason);
