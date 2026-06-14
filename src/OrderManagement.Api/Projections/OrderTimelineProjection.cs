using JasperFx.Events.Projections;
using Marten.Events.Aggregation;
using OrderManagement.Api.Domain;
using OrderManagement.Api.ReadModels;

namespace OrderManagement.Api.Projections;

/// <summary>
/// Async projection — runs via Wolverine's durable background daemon.
/// OrderTimeline has a slight lag after write but doesn't slow down command processing.
/// Use for audit trails, history views, or heavy aggregations.
/// </summary>
public partial class OrderTimelineProjection : SingleStreamProjection<OrderTimeline, Guid>
{
    public OrderTimeline Create(OrderPlaced e) => new()
    {
        Id = e.OrderId,
        Entries =
        [
            new OrderTimelineEntry("OrderPlaced", $"Order placed — total: {e.Total:C}", e.OccurredAt)
        ]
    };

    public void Apply(OrderValidated e, OrderTimeline timeline) =>
        timeline.Entries.Add(new OrderTimelineEntry("OrderValidated", "Order validated", e.OccurredAt));

    public void Apply(OrderFulfilled e, OrderTimeline timeline) =>
        timeline.Entries.Add(new OrderTimelineEntry(
            "OrderFulfilled", $"Fulfilled — tracking: {e.TrackingNumber}", e.OccurredAt));

    public void Apply(OrderCompleted e, OrderTimeline timeline) =>
        timeline.Entries.Add(new OrderTimelineEntry("OrderCompleted", "Order completed", e.OccurredAt));

    public void Apply(OrderCancelled e, OrderTimeline timeline) =>
        timeline.Entries.Add(new OrderTimelineEntry(
            "OrderCancelled", $"Cancelled — reason: {e.Reason}", e.OccurredAt));
}
