using MassTransit;
using Microsoft.Extensions.Logging;
using RealTimeOrderNotification.Application.Contracts;
using RealTimeOrderNotification.Application.Interfaces;

namespace RealTimeOrderNotification.Infrastructure.Messaging.Consumers;

/// <summary>
/// MassTransit consumer that listens to OrderStatusChangedMessage events from RabbitMQ.
/// This is the Notification Service — it handles:
///   1. In-app notifications via SignalR
///   2. Email notifications via the email service
/// 
/// MassTransit supports concurrent message processing by configuring
/// PrefetchCount and ConcurrentMessageLimit on the endpoint.
/// Multiple instances of this consumer can run for horizontal scaling.
/// </summary>
public class OrderStatusChangedConsumer : IConsumer<OrderStatusChangedMessage>
{
    private readonly INotificationHubService _notificationHub;
    private readonly IEmailService _emailService;
    private readonly IUserRepository _userRepository;
    private readonly ILogger<OrderStatusChangedConsumer> _logger;

    public OrderStatusChangedConsumer(
        INotificationHubService notificationHub,
        IEmailService emailService,
        IUserRepository userRepository,
        ILogger<OrderStatusChangedConsumer> logger)
    {
        _notificationHub = notificationHub;
        _emailService = emailService;
        _userRepository = userRepository;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderStatusChangedMessage> context)
    {
        var message = context.Message;

        _logger.LogInformation(
            "Consuming OrderStatusChangedMessage: Order {OrderId}, Status {Status}",
            message.OrderId, message.NewStatus);

        var user = await _userRepository.GetByIdAsync(message.UserId);
        if (user is null)
        {
            _logger.LogWarning("User {UserId} not found for order {OrderId}", message.UserId, message.OrderId);
            return;
        }

        var notificationMessage = $"Your order {message.OrderId} status has been updated to: {message.NewStatus}";

        // Send in-app notification via SignalR (real-time)
        await _notificationHub.SendNotificationAsync(
            message.UserId.ToString(),
            notificationMessage,
            context.CancellationToken);

        // Send email notification asynchronously
        await _emailService.SendAsync(
            user.Email,
            $"Order {message.OrderId} - Status Update",
            notificationMessage,
            context.CancellationToken);

        _logger.LogInformation(
            "Notifications sent for Order {OrderId} to User {UserId}",
            message.OrderId, message.UserId);
    }
}
