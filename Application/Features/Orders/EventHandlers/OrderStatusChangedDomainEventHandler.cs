using MassTransit;
using MediatR;
using Microsoft.Extensions.Logging;
using RealTimeOrderNotification.Application.Contracts;
using RealTimeOrderNotification.Domain.Events;

namespace RealTimeOrderNotification.Application.Features.Orders.EventHandlers;

/// <summary>
/// Handles the OrderStatusChangedDomainEvent by publishing a message to the message broker.
/// 
/// WHY THE OUTBOX PATTERN IS NECESSARY HERE:
/// ?????????????????????????????????????????
/// Without the outbox pattern, we face a dual-write problem:
///   1. We update the order status in the database
///   2. We publish a message to RabbitMQ
/// 
/// If step 1 succeeds but step 2 fails (network issue, broker down), the database
/// has a new status but no notification is ever sent — data inconsistency.
/// 
/// If step 2 succeeds but step 1 fails (DB error after publish), a notification
/// is sent for a status change that never actually happened.
/// 
/// The Outbox Pattern solves this by:
///   - Writing the outbox message to the SAME database transaction as the order update
///   - A background worker (MassTransit's built-in outbox delivery service) later reads
///     the outbox table and publishes messages to RabbitMQ
///   - This guarantees at-least-once delivery: if the DB commit succeeds,
///     the message WILL eventually be published
/// 
/// MassTransit's Entity Framework Outbox handles all of this automatically when
/// configured with AddEntityFrameworkOutbox.
/// </summary>
public class OrderStatusChangedDomainEventHandler : INotificationHandler<OrderStatusChangedDomainEvent>
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ILogger<OrderStatusChangedDomainEventHandler> _logger;

    public OrderStatusChangedDomainEventHandler(
        IPublishEndpoint publishEndpoint,
        ILogger<OrderStatusChangedDomainEventHandler> logger)
    {
        _publishEndpoint = publishEndpoint;
        _logger = logger;
    }

    public async Task Handle(OrderStatusChangedDomainEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Domain event received: Order {OrderId} status changed to {Status}",
            notification.OrderId, notification.NewStatus);

        // Publish to the message broker (via outbox if configured).
        // MassTransit's EF outbox intercepts this call and writes to the OutboxMessages table
        // instead of directly publishing to RabbitMQ — ensuring atomicity with the DB transaction.
        await _publishEndpoint.Publish(new OrderStatusChangedMessage
        {
            OrderId = notification.OrderId,
            UserId = notification.UserId,
            NewStatus = notification.NewStatus,
            OccurredAt = DateTime.UtcNow
        }, cancellationToken);

        _logger.LogInformation(
            "Published OrderStatusChangedMessage for Order {OrderId} to outbox/broker",
            notification.OrderId);
    }
}
