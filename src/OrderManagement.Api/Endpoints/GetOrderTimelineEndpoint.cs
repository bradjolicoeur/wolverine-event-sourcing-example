using Marten;
using OrderManagement.Api.ReadModels;
using Wolverine.Http;

namespace OrderManagement.Api.Endpoints;

/// <summary>
/// Returns the async OrderTimeline projection — may lag slightly behind the write side.
/// Use for audit trails and history views.
/// </summary>
public static class GetOrderTimelineEndpoint
{
    [WolverineGet("/api/orders/{orderId}/timeline")]
    public static Task<OrderTimeline?> Get(Guid orderId, IQuerySession session) =>
        session.LoadAsync<OrderTimeline>(orderId);
}
