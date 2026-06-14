namespace OrderManagement.Api.Domain;

public record OrderPlaced(Guid OrderId, Guid CustomerId, decimal Total, DateTimeOffset OccurredAt);
public record OrderValidated(Guid OrderId, DateTimeOffset OccurredAt);
public record OrderFulfilled(Guid OrderId, Guid CustomerId, string TrackingNumber, DateTimeOffset OccurredAt);
public record OrderCompleted(Guid OrderId, DateTimeOffset OccurredAt);
public record OrderCancelled(Guid OrderId, string Reason, DateTimeOffset OccurredAt);
