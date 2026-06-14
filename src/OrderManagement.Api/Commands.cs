namespace OrderManagement.Api;

// PlaceOrder is handled directly by the HTTP endpoint using the IStartStream side-effect pattern.
// The remaining commands are routed through Wolverine's aggregate handler workflow.

public record PlaceOrderRequest(Guid CustomerId, decimal Total);

// OrderId property name matches the aggregate type name + Id — Wolverine uses this
// convention to locate the correct Order event stream when loading the aggregate.
public record ValidateOrder(Guid OrderId);
public record FulfillOrder(Guid OrderId, string TrackingNumber);
public record CompleteOrder(Guid OrderId);
public record CancelOrder(Guid OrderId, string Reason);
