namespace OrderManagement.Api;

// Cascaded message — not a domain event. Wolverine routes this through the durable
// outbox after the FulfillOrder event stream write commits.
public record SendFulfillmentNotification(Guid OrderId, Guid CustomerId, string TrackingNumber);
