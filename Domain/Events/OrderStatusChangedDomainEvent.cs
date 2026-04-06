using RealTimeOrderNotification.Domain.Common;
using RealTimeOrderNotification.Domain.Enums;

namespace RealTimeOrderNotification.Domain.Events;

/// <summary>
/// Domain event raised when an order's status changes.
/// This event is handled in the application layer, where it is
/// persisted to the outbox table (in the same DB transaction as the order update)
/// and later published to RabbitMQ via MassTransit.
/// </summary>
public sealed record OrderStatusChangedDomainEvent(
    Guid OrderId,
    Guid UserId,
    OrderStatus NewStatus) : IDomainEvent;
