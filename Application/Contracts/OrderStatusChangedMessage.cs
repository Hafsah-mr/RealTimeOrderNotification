using RealTimeOrderNotification.Domain.Enums;

namespace RealTimeOrderNotification.Application.Contracts;

/// <summary>
/// Message contract published to the message broker (RabbitMQ via MassTransit).
/// This is the contract shared between publisher (Order Service) and consumer (Notification Service).
/// Kept in the Application layer so both sides reference the same contract.
/// </summary>
public record OrderStatusChangedMessage
{
    public Guid OrderId { get; init; }
    public Guid UserId { get; init; }
    public OrderStatus NewStatus { get; init; }
    public DateTime OccurredAt { get; init; }
}
