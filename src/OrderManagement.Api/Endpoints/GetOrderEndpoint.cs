using Marten;
using OrderManagement.Api.ReadModels;
using Wolverine.Http;

namespace OrderManagement.Api.Endpoints;

/// <summary>
/// Returns the inline OrderSummary projection — always consistent with the event stream.
/// </summary>
public static class GetOrderEndpoint
{
    [WolverineGet("/api/orders/{orderId}")]
    public static Task<OrderSummary?> Get(Guid orderId, IQuerySession session) =>
        session.LoadAsync<OrderSummary>(orderId);
}
