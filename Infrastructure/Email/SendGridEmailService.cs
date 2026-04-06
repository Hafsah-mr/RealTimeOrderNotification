using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using RealTimeOrderNotification.Application.Interfaces;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace RealTimeOrderNotification.Infrastructure.Email;

/// <summary>
/// Production email service using SendGrid.
/// Configure with SendGrid:ApiKey and SendGrid:FromEmail in appsettings.json.
/// To use, register this instead of MockEmailService in DI.
/// </summary>
public class SendGridEmailService : IEmailService
{
    private readonly ISendGridClient _client;
    private readonly string _fromEmail;
    private readonly ILogger<SendGridEmailService> _logger;

    public SendGridEmailService(
        IConfiguration configuration,
        ILogger<SendGridEmailService> logger)
    {
        var apiKey = configuration["SendGrid:ApiKey"]
            ?? throw new InvalidOperationException("SendGrid:ApiKey not configured.");
        _fromEmail = configuration["SendGrid:FromEmail"]
            ?? throw new InvalidOperationException("SendGrid:FromEmail not configured.");

        _client = new SendGridClient(apiKey);
        _logger = logger;
    }

    public async Task SendAsync(string toEmail, string subject, string body, CancellationToken cancellationToken = default)
    {
        var msg = new SendGridMessage
        {
            From = new EmailAddress(_fromEmail, "Order Notifications"),
            Subject = subject,
            PlainTextContent = body,
            HtmlContent = $"<p>{body}</p>"
        };
        msg.AddTo(new EmailAddress(toEmail));

        var response = await _client.SendEmailAsync(msg, cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            var responseBody = await response.Body.ReadAsStringAsync(cancellationToken);
            _logger.LogError("SendGrid email failed: {StatusCode} - {Body}",
                response.StatusCode, responseBody);
        }
        else
        {
            _logger.LogInformation("Email sent to {To} via SendGrid", toEmail);
        }
    }
}
