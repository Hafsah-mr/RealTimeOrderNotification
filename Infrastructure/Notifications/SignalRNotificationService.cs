using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using RealTimeOrderNotification.Application.Interfaces;

namespace RealTimeOrderNotification.Infrastructure.Notifications;

/// <summary>
/// Sends real-time in-app notifications to connected clients via SignalR.
/// Messages are sent to a group identified by the user's ID.
/// </summary>
public class SignalRNotificationService : INotificationHubService
{
    private readonly IHubContext<OrderNotificationHub> _hubContext;
    private readonly ILogger<SignalRNotificationService> _logger;

    public SignalRNotificationService(
        IHubContext<OrderNotificationHub> hubContext,
        ILogger<SignalRNotificationService> logger)
    {
        _hubContext = hubContext;
        _logger = logger;
    }

    public async Task SendNotificationAsync(string userId, string message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Sending SignalR notification to user {UserId}: {Message}", userId, message);

        await _hubContext.Clients.Group(userId)
            .SendAsync("ReceiveOrderNotification", message, cancellationToken);
    }
}
