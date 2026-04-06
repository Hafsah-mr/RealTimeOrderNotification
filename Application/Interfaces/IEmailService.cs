namespace RealTimeOrderNotification.Application.Interfaces;

/// <summary>
/// Abstraction for sending email notifications.
/// Implemented with SendGrid in production, mock for development/testing.
/// </summary>
public interface IEmailService
{
    Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default);
}
