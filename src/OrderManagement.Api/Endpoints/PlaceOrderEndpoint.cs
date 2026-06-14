using OrderManagement.Api.Domain;
using Wolverine.Http;
using Wolverine.Marten;

namespace OrderManagement.Api.Endpoints;

/// <summary>
/// Creates a new order by starting a fresh Marten event stream.
/// Uses the IStartStream side-effect pattern — no IDocumentSession needed.
/// Wolverine executes the side effect and calls SaveChangesAsync automatically.
/// </summary>
public static class PlaceOrderEndpoint
{
    [WolverinePost("/api/orders")]
    public static (CreationResponse<Guid>, IStartStream) Post(PlaceOrderRequest request)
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
}
