using FluentAssertions;
using OrderManagement.Api.Domain;

namespace OrderManagement.Tests.Domain;

/// <summary>
/// Unit tests for Order aggregate business logic.
/// No database, no framework — pure domain rules tested in isolation.
/// The aggregate's business methods return events rather than mutating state directly,
/// which is what makes this testing pattern possible.
/// </summary>
public class OrderAggregateTests
{
    private static Order BuildOrder(params object[] events)
    {
        var order = new Order();
        foreach (var @event in events)
        {
            switch (@event)
            {
                case OrderPlaced e: order.Apply(e); break;
                case OrderValidated e: order.Apply(e); break;
                case OrderFulfilled e: order.Apply(e); break;
                case OrderCompleted e: order.Apply(e); break;
                case OrderCancelled e: order.Apply(e); break;
            }
        }
        return order;
    }

    private static OrderPlaced PlacedEvent(Guid? orderId = null) =>
        new(orderId ?? Guid.NewGuid(), Guid.NewGuid(), 99.99m, DateTimeOffset.UtcNow);

    // --- Validate ---

    [Fact]
    public void Validate_WhenPlaced_ReturnsOrderValidatedEvent()
    {
        var placed = PlacedEvent();
        var order = BuildOrder(placed);

        var result = order.Validate();

        result.Should().BeOfType<OrderValidated>();
        result.OrderId.Should().Be(placed.OrderId);
    }

    [Fact]
    public void Validate_WhenAlreadyValidated_Throws()
    {
        var placed = PlacedEvent();
        var order = BuildOrder(placed, new OrderValidated(placed.OrderId, DateTimeOffset.UtcNow));

        var act = () => order.Validate();

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Validated*");
    }

    [Fact]
    public void Validate_WhenCancelled_Throws()
    {
        var placed = PlacedEvent();
        var order = BuildOrder(
            placed,
            new OrderCancelled(placed.OrderId, "Changed mind", DateTimeOffset.UtcNow));

        var act = () => order.Validate();

        act.Should().Throw<InvalidOperationException>();
    }

    // --- Fulfill ---

    [Fact]
    public void Fulfill_WhenValidated_ReturnsOrderFulfilledEvent()
    {
        var placed = PlacedEvent();
        var order = BuildOrder(
            placed,
            new OrderValidated(placed.OrderId, DateTimeOffset.UtcNow));

        var result = order.Fulfill("TRACK-123");

        result.Should().BeOfType<OrderFulfilled>();
        result.TrackingNumber.Should().Be("TRACK-123");
        result.CustomerId.Should().Be(placed.CustomerId);
    }

    [Fact]
    public void Fulfill_WhenNotValidated_Throws()
    {
        var order = BuildOrder(PlacedEvent());

        var act = () => order.Fulfill("TRACK-123");

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*Placed*");
    }

    [Fact]
    public void Fulfill_WithEmptyTrackingNumber_Throws()
    {
        var placed = PlacedEvent();
        var order = BuildOrder(placed, new OrderValidated(placed.OrderId, DateTimeOffset.UtcNow));

        var act = () => order.Fulfill("");

        act.Should().Throw<ArgumentException>();
    }

    // --- Complete ---

    [Fact]
    public void Complete_WhenFulfilled_ReturnsOrderCompletedEvent()
    {
        var placed = PlacedEvent();
        var order = BuildOrder(
            placed,
            new OrderValidated(placed.OrderId, DateTimeOffset.UtcNow),
            new OrderFulfilled(placed.OrderId, placed.CustomerId, "TRACK-123", DateTimeOffset.UtcNow));

        var result = order.Complete();

        result.Should().BeOfType<OrderCompleted>();
        result.OrderId.Should().Be(placed.OrderId);
    }

    [Fact]
    public void Complete_WhenNotFulfilled_Throws()
    {
        var placed = PlacedEvent();
        var order = BuildOrder(placed, new OrderValidated(placed.OrderId, DateTimeOffset.UtcNow));

        var act = () => order.Complete();

        act.Should().Throw<InvalidOperationException>();
    }

    // --- Cancel ---

    [Fact]
    public void Cancel_WhenPlaced_ReturnsOrderCancelledEvent()
    {
        var placed = PlacedEvent();
        var order = BuildOrder(placed);

        var result = order.Cancel("Customer requested");

        result.Should().BeOfType<OrderCancelled>();
        result.Reason.Should().Be("Customer requested");
    }

    [Fact]
    public void Cancel_WhenCompleted_Throws()
    {
        var placed = PlacedEvent();
        var order = BuildOrder(
            placed,
            new OrderValidated(placed.OrderId, DateTimeOffset.UtcNow),
            new OrderFulfilled(placed.OrderId, placed.CustomerId, "TRACK-123", DateTimeOffset.UtcNow),
            new OrderCompleted(placed.OrderId, DateTimeOffset.UtcNow));

        var act = () => order.Cancel("Changed mind");

        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*completed*");
    }

    [Fact]
    public void Cancel_WithEmptyReason_Throws()
    {
        var order = BuildOrder(PlacedEvent());

        var act = () => order.Cancel("");

        act.Should().Throw<ArgumentException>();
    }

    // --- State machine coverage ---

    [Fact]
    public void StatusTransitions_FollowExpectedSequence()
    {
        var placed = PlacedEvent();
        var order = new Order();

        order.Apply(placed);
        order.Status.Should().Be(OrderStatus.Placed);

        var validated = order.Validate();
        order.Apply(validated);
        order.Status.Should().Be(OrderStatus.Validated);

        var fulfilled = order.Fulfill("TRACK-456");
        order.Apply(fulfilled);
        order.Status.Should().Be(OrderStatus.Fulfilled);

        var completed = order.Complete();
        order.Apply(completed);
        order.Status.Should().Be(OrderStatus.Completed);
    }
}
