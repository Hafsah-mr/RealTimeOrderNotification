using Microsoft.Extensions.Logging;
using RealTimeOrderNotification.Application.Interfaces;

namespace RealTimeOrderNotification.Infrastructure.Email;

/// <summary>
/// Mock email service for development and testing.
/// In production, replace with SendGridEmailService.
/// Logs email content instead of actually sending.
/// </summary>
public class MockEmailService : IEmailService
{
    private readonly ILogger<MockEmailService> _logger;

    public MockEmailService(ILogger<MockEmailService> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[MOCK EMAIL] To: {To}, Subject: {Subject}, Body: {Body}",
            toEmail, subject, body);

        return Task.CompletedTask;
    }
}
