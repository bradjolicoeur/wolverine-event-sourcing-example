using Marten;
using Wolverine.Http;

namespace OrderManagement.Api.Endpoints;

/// <summary>
/// Replays the raw event stream — returns every event in order.
/// Useful for debugging and audit.
/// </summary>
public static class GetOrderEventsEndpoint
{
    [WolverineGet("/api/orders/{orderId}/events")]
    public static async Task<IResult> Get(Guid orderId, IQuerySession session)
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
