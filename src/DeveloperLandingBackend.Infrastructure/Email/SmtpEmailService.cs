using System.Net;
using System.Net.Mail;
using System.Text;
using DeveloperLandingBackend.Application.Abstractions;
using DeveloperLandingBackend.Domain.Contacts;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace DeveloperLandingBackend.Infrastructure.Email;

public sealed class SmtpEmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SmtpEmailService> _logger;

    public SmtpEmailService(IConfiguration configuration, ILogger<SmtpEmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<EmailDeliveryResult> SendContactNotificationAsync(
        ContactRequest request,
        AiAnalysisResult analysis,
        CancellationToken cancellationToken = default)
    {
        var host = _configuration["Email:Host"];
        var from = _configuration["Email:From"];
        var to = _configuration["Email:To"];

        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
        {
            _logger.LogWarning("SMTP email configuration is missing required non-secret values");
            return new EmailDeliveryResult(false, EmailDeliveryStatus.configuration_missing, null, "configuration_missing");
        }

        try
        {
            using var message = new MailMessage(from, to)
            {
                Subject = $"Landing contact: {analysis.Classification}",
                Body = BuildBody(request, analysis),
                BodyEncoding = Encoding.UTF8,
                SubjectEncoding = Encoding.UTF8
            };

#pragma warning disable SYSLIB0014
            using var client = new SmtpClient(host, GetPort())
            {
                EnableSsl = true
            };
#pragma warning restore SYSLIB0014

            var username = _configuration["Email:Username"];
            var password = _configuration["Email:Password"];

            if (!string.IsNullOrWhiteSpace(username) && !string.IsNullOrWhiteSpace(password))
            {
                client.Credentials = new NetworkCredential(username, password);
            }

            await client.SendMailAsync(message, cancellationToken);

            return new EmailDeliveryResult(true, EmailDeliveryStatus.sent, Guid.NewGuid().ToString("N"), null);
        }
        catch (SmtpException exception)
        {
            _logger.LogError(exception, "SMTP email delivery failed with status {StatusCode}", exception.StatusCode);
            return new EmailDeliveryResult(false, EmailDeliveryStatus.smtp_error, null, "smtp_error");
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Unexpected email delivery failure");
            return new EmailDeliveryResult(false, EmailDeliveryStatus.unexpected_error, null, "unexpected_error");
        }
    }

    private int GetPort()
    {
        return int.TryParse(_configuration["Email:Port"], out var port) ? port : 587;
    }

    private static string BuildBody(ContactRequest request, AiAnalysisResult analysis)
    {
        var builder = new StringBuilder();
        builder.AppendLine("New landing-page contact request");
        builder.AppendLine();
        builder.AppendLine($"Name: {request.Name}");
        builder.AppendLine($"Phone: {request.Phone}");
        builder.AppendLine($"Email: {request.Email}");
        builder.AppendLine($"Received UTC: {request.ReceivedAtUtc:O}");
        builder.AppendLine();
        builder.AppendLine("Comment:");
        builder.AppendLine(request.Comment);
        builder.AppendLine();
        builder.AppendLine("AI analysis:");
        builder.AppendLine($"Classification: {analysis.Classification}");
        builder.AppendLine($"Sentiment: {analysis.Sentiment}");
        builder.AppendLine($"Used fallback: {analysis.UsedFallback}");
        builder.AppendLine($"Provider status: {analysis.ProviderStatus}");
        builder.AppendLine($"Draft response: {analysis.DraftResponse}");

        return builder.ToString();
    }
}
