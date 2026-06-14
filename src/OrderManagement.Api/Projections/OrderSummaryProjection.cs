using JasperFx.Events.Projections;
using Marten.Events.Aggregation;
using OrderManagement.Api.Domain;
using OrderManagement.Api.ReadModels;

namespace OrderManagement.Api.Projections;

/// <summary>
/// Inline projection — updates synchronously during SaveChangesAsync.
/// OrderSummary is always consistent with the event stream at commit time.
/// Use for data that needs to be immediately queryable after a command returns.
/// </summary>
public partial class OrderSummaryProjection : SingleStreamProjection<OrderSummary, Guid>
{
    public OrderSummary Create(OrderPlaced e) => new()
    {
        Id = e.OrderId,
        CustomerId = e.CustomerId,
        Total = e.Total,
        Status = "Placed",
        CreatedAt = e.OccurredAt,
        LastUpdatedAt = e.OccurredAt
    };

    public void Apply(OrderValidated e, OrderSummary summary)
    {
        summary.Status = "Validated";
        summary.LastUpdatedAt = e.OccurredAt;
    }

    public void Apply(OrderFulfilled e, OrderSummary summary)
    {
        summary.Status = "Fulfilled";
        summary.TrackingNumber = e.TrackingNumber;
        summary.LastUpdatedAt = e.OccurredAt;
    }

    public void Apply(OrderCompleted e, OrderSummary summary)
    {
        summary.Status = "Completed";
        summary.LastUpdatedAt = e.OccurredAt;
    }

    public void Apply(OrderCancelled e, OrderSummary summary)
    {
        summary.Status = "Cancelled";
        summary.LastUpdatedAt = e.OccurredAt;
    }
}
