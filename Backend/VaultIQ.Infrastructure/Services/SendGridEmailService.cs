using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SendGrid;
using SendGrid.Helpers.Mail;
using VaultIQ.Application.Common.Settings;
using VaultIQ.Application.Interfaces;

namespace VaultIQ.Infrastructure.Services;

public class SendGridEmailService : IEmailService
{
    private readonly SendGridSettings _settings;
    private readonly ILogger<SendGridEmailService> _logger;

    public SendGridEmailService(IOptions<SendGridSettings> settings, ILogger<SendGridEmailService> logger)
    {
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task SendVerificationEmailAsync(string email, string token)
    {
        // Mock link for now, would typically be a frontend route
        var link = $"http://localhost:4200/verify-email?email={email}&token={token}";
        await SendEmailAsync(email, "Verify Your VaultIQ Email", $"Please verify your email by clicking: {link}");
    }

    public async Task SendPasswordResetEmailAsync(string email, string token)
    {
        var link = $"http://localhost:4200/reset-password?email={email}&token={token}";
        await SendEmailAsync(email, "Reset Your VaultIQ Password", $"Reset your password by clicking: {link}");
    }

    private async Task SendEmailAsync(string to, string subject, string plainTextContent)
    {
        if (string.IsNullOrEmpty(_settings.ApiKey))
        {
            _logger.LogWarning("SendGrid API Key is missing. Simulating email send to {To}: {Subject}", to, subject);
            return;
        }

        var client = new SendGridClient(_settings.ApiKey);
        var from = new EmailAddress(_settings.FromEmail, "VaultIQ");
        var toEmail = new EmailAddress(to);
        var msg = MailHelper.CreateSingleEmail(from, toEmail, subject, plainTextContent, null);
        
        var response = await client.SendEmailAsync(msg);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogError("Failed to send email to {To}. Status: {Status}", to, response.StatusCode);
        }
    }
}
