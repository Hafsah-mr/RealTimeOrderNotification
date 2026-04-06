using Microsoft.AspNetCore.SignalR;

namespace RealTimeOrderNotification.Infrastructure.Notifications;

/// <summary>
/// SignalR hub for real-time in-app order notifications.
/// Clients connect to this hub and join a group based on their UserId.
/// When an order status changes, the notification is pushed to the user's group.
/// </summary>
public class OrderNotificationHub : Hub
{
    /// <summary>
    /// Called by clients after connecting to register for notifications.
    /// The client provides their UserId, and is added to a SignalR group
    /// so they receive targeted notifications.
    /// </summary>
    public async Task JoinUserGroup(string userId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, userId);
    }

    public async Task LeaveUserGroup(string userId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);
    }
}
