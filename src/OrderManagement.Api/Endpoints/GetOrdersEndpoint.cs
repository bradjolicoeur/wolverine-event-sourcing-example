using Marten;
using OrderManagement.Api.ReadModels;
using Wolverine.Http;

namespace OrderManagement.Api.Endpoints;

/// <summary>
/// Returns all orders. In production, add pagination.
/// </summary>
public static class GetOrdersEndpoint
{
    [WolverineGet("/api/orders")]
    public static Task<IReadOnlyList<OrderSummary>> Get(IQuerySession session) =>
        session.Query<OrderSummary>().ToListAsync();
}
