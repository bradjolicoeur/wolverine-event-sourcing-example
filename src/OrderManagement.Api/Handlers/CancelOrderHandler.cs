using OrderManagement.Api.Domain;
using Wolverine.Marten;

namespace OrderManagement.Api.Handlers;

[AggregateHandler]
public static class CancelOrderHandler
{
    public static OrderCancelled Handle(CancelOrder command, Order order) =>
        order.Cancel(command.Reason);
}
