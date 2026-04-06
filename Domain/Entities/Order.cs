using RealTimeOrderNotification.Domain.Common;
using RealTimeOrderNotification.Domain.Enums;
using RealTimeOrderNotification.Domain.Events;

namespace RealTimeOrderNotification.Domain.Entities;

/// <summary>
/// Represents a customer order.
/// Contains domain logic for status transitions and raises domain events on status changes.
/// </summary>
public class Order : BaseEntity
{
    public Guid UserId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public OrderStatus Status { get; private set; }

    // Navigation property
    public User User { get; private set; } = null!;

    private Order() { } // EF Core constructor

    public static Order Create(Guid userId, string productName, decimal amount)
    {
        var order = new Order
        {
            UserId = userId,
            ProductName = productName,
            Amount = amount,
            Status = OrderStatus.Placed
        };

        order.RaiseDomainEvent(new OrderStatusChangedDomainEvent(
            order.Id, userId, OrderStatus.Placed));

        return order;
    }

    /// <summary>
    /// Transitions order status and raises a domain event.
    /// Enforces valid transitions: Placed ? Shipped ? Delivered.
    /// </summary>
    public void UpdateStatus(OrderStatus newStatus)
    {
        if (!IsValidTransition(newStatus))
            throw new InvalidOperationException(
                $"Cannot transition from {Status} to {newStatus}.");

        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;

        RaiseDomainEvent(new OrderStatusChangedDomainEvent(Id, UserId, newStatus));
    }

    private bool IsValidTransition(OrderStatus newStatus)
    {
        return (Status, newStatus) switch
        {
            (OrderStatus.Placed, OrderStatus.Shipped) => true,
            (OrderStatus.Shipped, OrderStatus.Delivered) => true,
            _ => false
        };
    }
}
