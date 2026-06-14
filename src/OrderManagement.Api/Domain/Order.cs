namespace OrderManagement.Api.Domain;

/// <summary>
/// The Order aggregate. Wolverine loads this from the event stream when processing commands.
/// Apply methods replay the event history to rebuild current state.
/// Business methods enforce invariants and return domain events — they do not mutate state directly.
/// </summary>
public class Order
{
    public Guid Id { get; private set; }
    public Guid CustomerId { get; private set; }
    public decimal Total { get; private set; }
    public OrderStatus Status { get; private set; }
    public string? TrackingNumber { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset LastUpdatedAt { get; private set; }

    // Marten calls these Apply methods when replaying the event stream to rebuild state.
    // They should never throw — they are pure state transitions.
    public void Apply(OrderPlaced e)
    {
        Id = e.OrderId;
        CustomerId = e.CustomerId;
        Total = e.Total;
        Status = OrderStatus.Placed;
        CreatedAt = e.OccurredAt;
        LastUpdatedAt = e.OccurredAt;
    }

    public void Apply(OrderValidated e)
    {
        Status = OrderStatus.Validated;
        LastUpdatedAt = e.OccurredAt;
    }

    public void Apply(OrderFulfilled e)
    {
        TrackingNumber = e.TrackingNumber;
        Status = OrderStatus.Fulfilled;
        LastUpdatedAt = e.OccurredAt;
    }

    public void Apply(OrderCompleted e)
    {
        Status = OrderStatus.Completed;
        LastUpdatedAt = e.OccurredAt;
    }

    public void Apply(OrderCancelled e)
    {
        Status = OrderStatus.Cancelled;
        LastUpdatedAt = e.OccurredAt;
    }

    // Business methods enforce invariants before producing events.
    // Returning the event (rather than appending it directly) keeps the aggregate
    // testable without a database.

    public OrderValidated Validate()
    {
        if (Status != OrderStatus.Placed)
            throw new InvalidOperationException($"Cannot validate an order in {Status} status.");

        return new OrderValidated(Id, DateTimeOffset.UtcNow);
    }

    public OrderFulfilled Fulfill(string trackingNumber)
    {
        if (Status != OrderStatus.Validated)
            throw new InvalidOperationException($"Cannot fulfill an order in {Status} status.");

        if (string.IsNullOrWhiteSpace(trackingNumber))
            throw new ArgumentException("Tracking number is required.", nameof(trackingNumber));

        return new OrderFulfilled(Id, CustomerId, trackingNumber, DateTimeOffset.UtcNow);
    }

    public OrderCompleted Complete()
    {
        if (Status != OrderStatus.Fulfilled)
            throw new InvalidOperationException($"Cannot complete an order in {Status} status.");

        return new OrderCompleted(Id, DateTimeOffset.UtcNow);
    }

    public OrderCancelled Cancel(string reason)
    {
        if (Status == OrderStatus.Completed)
            throw new InvalidOperationException("Cannot cancel a completed order.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Cancellation reason is required.", nameof(reason));

        return new OrderCancelled(Id, reason, DateTimeOffset.UtcNow);
    }
}

public enum OrderStatus { Placed, Validated, Fulfilled, Completed, Cancelled }
