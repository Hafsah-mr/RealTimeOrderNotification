using RealTimeOrderNotification.Domain.Entities;
using RealTimeOrderNotification.Domain.Enums;
using RealTimeOrderNotification.Domain.Events;

namespace RealTimeOrderNotification.Tests.Domain;

public class OrderTests
{
    [Fact]
    public void Create_ShouldSetStatusToPlaced()
    {
        var order = Order.Create(Guid.NewGuid(), "Laptop", 999.99m);

        Assert.Equal(OrderStatus.Placed, order.Status);
    }

    [Fact]
    public void Create_ShouldRaiseOrderStatusChangedDomainEvent()
    {
        var userId = Guid.NewGuid();
        var order = Order.Create(userId, "Laptop", 999.99m);

        var domainEvent = Assert.Single(order.DomainEvents);
        var statusEvent = Assert.IsType<OrderStatusChangedDomainEvent>(domainEvent);
        Assert.Equal(order.Id, statusEvent.OrderId);
        Assert.Equal(userId, statusEvent.UserId);
        Assert.Equal(OrderStatus.Placed, statusEvent.NewStatus);
    }

    [Fact]
    public void Create_ShouldSetProductNameAndAmount()
    {
        var order = Order.Create(Guid.NewGuid(), "Keyboard", 49.99m);

        Assert.Equal("Keyboard", order.ProductName);
        Assert.Equal(49.99m, order.Amount);
    }

    [Fact]
    public void UpdateStatus_PlacedToShipped_ShouldSucceed()
    {
        var order = Order.Create(Guid.NewGuid(), "Laptop", 999.99m);
        order.ClearDomainEvents();

        order.UpdateStatus(OrderStatus.Shipped);

        Assert.Equal(OrderStatus.Shipped, order.Status);
    }

    [Fact]
    public void UpdateStatus_ShippedToDelivered_ShouldSucceed()
    {
        var order = Order.Create(Guid.NewGuid(), "Laptop", 999.99m);
        order.UpdateStatus(OrderStatus.Shipped);
        order.ClearDomainEvents();

        order.UpdateStatus(OrderStatus.Delivered);

        Assert.Equal(OrderStatus.Delivered, order.Status);
    }

    [Fact]
    public void UpdateStatus_ShouldRaiseDomainEvent()
    {
        var userId = Guid.NewGuid();
        var order = Order.Create(userId, "Laptop", 999.99m);
        order.ClearDomainEvents();

        order.UpdateStatus(OrderStatus.Shipped);

        var domainEvent = Assert.Single(order.DomainEvents);
        var statusEvent = Assert.IsType<OrderStatusChangedDomainEvent>(domainEvent);
        Assert.Equal(order.Id, statusEvent.OrderId);
        Assert.Equal(userId, statusEvent.UserId);
        Assert.Equal(OrderStatus.Shipped, statusEvent.NewStatus);
    }

    [Fact]
    public void UpdateStatus_ShouldSetUpdatedAt()
    {
        var order = Order.Create(Guid.NewGuid(), "Laptop", 999.99m);

        order.UpdateStatus(OrderStatus.Shipped);

        Assert.NotNull(order.UpdatedAt);
    }

    [Theory]
    [InlineData(OrderStatus.Placed, OrderStatus.Delivered)]
    [InlineData(OrderStatus.Placed, OrderStatus.Placed)]
    [InlineData(OrderStatus.Shipped, OrderStatus.Placed)]
    [InlineData(OrderStatus.Delivered, OrderStatus.Shipped)]
    [InlineData(OrderStatus.Delivered, OrderStatus.Placed)]
    public void UpdateStatus_InvalidTransition_ShouldThrowInvalidOperationException(
        OrderStatus current, OrderStatus target)
    {
        var order = Order.Create(Guid.NewGuid(), "Laptop", 999.99m);

        // Advance to the 'current' status
        if (current >= OrderStatus.Shipped)
            order.UpdateStatus(OrderStatus.Shipped);
        if (current >= OrderStatus.Delivered)
            order.UpdateStatus(OrderStatus.Delivered);

        Assert.Throws<InvalidOperationException>(() => order.UpdateStatus(target));
    }

    [Fact]
    public void ClearDomainEvents_ShouldRemoveAllEvents()
    {
        var order = Order.Create(Guid.NewGuid(), "Laptop", 999.99m);

        order.ClearDomainEvents();

        Assert.Empty(order.DomainEvents);
    }
}
