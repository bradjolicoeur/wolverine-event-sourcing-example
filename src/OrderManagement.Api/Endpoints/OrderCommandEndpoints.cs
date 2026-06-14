using Microsoft.AspNetCore.Mvc;
using OrderManagement.Api.Domain;
using Wolverine;
using Wolverine.Http;
using Wolverine.Marten;

namespace OrderManagement.Api.Endpoints;

/// <summary>
/// HTTP endpoints for creating and transitioning orders.
/// </summary>
public static class OrderCommandEndpoints
{
    /// <summary>
    /// Creates a new order by starting a fresh Marten event stream.
    /// Uses the IStartStream side-effect pattern — no IDocumentSession needed.
    /// Wolverine executes the side effect and calls SaveChangesAsync automatically.
    /// </summary>
    [WolverinePost("/api/orders")]
    public static (CreationResponse<Guid>, IStartStream) PlaceOrder(PlaceOrderRequest request)
    {
        var orderId = Guid.NewGuid();

        var @event = new OrderPlaced(
            orderId,
            request.CustomerId,
            request.Total,
            DateTimeOffset.UtcNow);

        // MartenOps.StartStream creates a typed stream and returns a side-effect
        // that Wolverine executes within the current transaction.
        var startStream = MartenOps.StartStream<Order>(orderId, @event);

        return (new CreationResponse<Guid>($"/api/orders/{orderId}", orderId), startStream);
    }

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
