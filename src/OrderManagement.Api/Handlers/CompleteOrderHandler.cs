using OrderManagement.Api.Domain;
using Wolverine.Marten;

namespace OrderManagement.Api.Handlers;

[AggregateHandler]
public static class CompleteOrderHandler
{
    public static OrderCompleted Handle(CompleteOrder command, Order order) =>
        order.Complete();
}
