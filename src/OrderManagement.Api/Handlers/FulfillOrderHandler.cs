using JasperFx.Events;
using OrderManagement.Api.Domain;
using Wolverine;
using Wolverine.Marten;

namespace OrderManagement.Api.Handlers;

/// <summary>
/// FulfillOrder appends a domain event AND cascades a SendFulfillmentNotification message.
/// IEventStream gives direct access to the aggregate and lets us append the event manually,
/// while IMessageContext publishes the notification through Wolverine's durable outbox.
/// Both happen within the same transaction — either both commit or neither does.
/// </summary>
[AggregateHandler]
public static class FulfillOrderHandler
{
    public static async Task Handle(
        FulfillOrder command,
        IEventStream<Order> stream,
        IMessageContext context)
    {
        var order = stream.Aggregate
            ?? throw new InvalidOperationException($"Order {command.OrderId} not found.");

        var fulfilled = order.Fulfill(command.TrackingNumber);
        stream.AppendOne(fulfilled);

        // This message goes through Wolverine's durable outbox — retried on failure,
        // not published until the event stream write commits.
        await context.PublishAsync(new SendFulfillmentNotification(
            order.Id,
            order.CustomerId,
            command.TrackingNumber));
    }
}
