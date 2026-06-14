using OrderManagement.Api.Domain;
using Wolverine.Marten;

namespace OrderManagement.Api.Handlers;

/// <summary>
/// Wolverine loads the Order aggregate from the event stream using command.OrderId (naming convention).
/// The handler returns the domain event; Wolverine appends it to the stream and calls SaveChangesAsync.
/// </summary>
[AggregateHandler]
public static class ValidateOrderHandler
{
    public static OrderValidated Handle(ValidateOrder command, Order order) =>
        order.Validate();
}
