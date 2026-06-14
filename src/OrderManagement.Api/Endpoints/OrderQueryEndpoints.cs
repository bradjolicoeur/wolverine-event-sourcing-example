using Marten;
using OrderManagement.Api.ReadModels;
using Wolverine.Http;

namespace OrderManagement.Api.Endpoints;

/// <summary>
/// Read-side endpoints. These query Marten's document store directly — no Wolverine involved.
/// CQRS: the read model is completely decoupled from the command side.
/// </summary>
public static class OrderQueryEndpoints
{
    // Returns the inline OrderSummary projection — always consistent with the event stream.
    [WolverineGet("/api/orders/{orderId}")]
    public static Task<OrderSummary?> GetOrder(Guid orderId, IQuerySession session) =>
        session.LoadAsync<OrderSummary>(orderId);

    // Returns all orders. In production, add pagination.
    [WolverineGet("/api/orders")]
    public static Task<IReadOnlyList<OrderSummary>> GetOrders(IQuerySession session) =>
        session.Query<OrderSummary>().ToListAsync();

    // Returns the async OrderTimeline projection — may lag slightly behind the write side.
    // Use for audit trails and history views.
    [WolverineGet("/api/orders/{orderId}/timeline")]
    public static Task<OrderTimeline?> GetOrderTimeline(Guid orderId, IQuerySession session) =>
        session.LoadAsync<OrderTimeline>(orderId);

    // Replays the raw event stream — returns every event in order.
    // Useful for debugging and audit.
    [WolverineGet("/api/orders/{orderId}/events")]
    public static async Task<IResult> GetOrderEvents(Guid orderId, IQuerySession session)
    {
        var events = await session.Events.FetchStreamAsync(orderId);

        if (events.Count == 0)
            return Results.NotFound();

        var result = events.Select(e => new
        {
            e.Sequence,
            EventType = e.EventTypeName,
            e.Version,
            e.Timestamp,
            Data = e.Data
        });

        return Results.Ok(result);
    }
}
