namespace RealTimeOrderNotification.Application.Interfaces;

/// <summary>
/// Abstraction for sending real-time in-app notifications.
/// Implemented via SignalR in the infrastructure layer.
/// </summary>
public interface INotificationHubService
{
    Task SendNotificationAsync(string userId, string message, CancellationToken cancellationToken = default);
}
