namespace RealTimeOrderNotification.Domain.Enums;

/// <summary>
/// Represents the lifecycle status of an order.
/// Orders transition: Placed ? Shipped ? Delivered.
/// </summary>
public enum OrderStatus
{
    Placed = 0,
    Shipped = 1,
    Delivered = 2
}
