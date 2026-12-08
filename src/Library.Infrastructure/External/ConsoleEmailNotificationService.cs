using Library.Application.Interfaces.Infrastructure;
using Microsoft.Extensions.Logging;

namespace Library.Infrastructure.External;

/// <summary>
/// External notification adapter. Logs emails locally and can be swapped for SMTP / SendGrid without touching Application.
/// </summary>
public class ConsoleEmailNotificationService(ILogger<ConsoleEmailNotificationService> logger) : IEmailNotificationService
{
    public Task SendAsync(string toEmail, string subject, string body, CancellationToken ct = default)
    {
        logger.LogInformation("Email queued -> To: {To} | Subject: {Subject} | Body: {Body}", toEmail, subject, body);
        return Task.CompletedTask;
    }
}
