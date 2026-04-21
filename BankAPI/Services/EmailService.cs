using System.Net;
using System.Net.Mail;

namespace BankAPI.Services;

public interface IEmailService
{
    Task<bool> SendEmailAsync(string toEmail, string subject, string body);
    bool IsConfigured { get; }
}

public class GmailEmailService : IEmailService
{
    private readonly string? _email;
    private readonly string? _appPassword;
    private readonly ILogger<GmailEmailService> _logger;

    public bool IsConfigured =>
        !string.IsNullOrEmpty(_email) &&
        !string.IsNullOrEmpty(_appPassword) &&
        _email.Contains("@");

    public GmailEmailService(IConfiguration config, ILogger<GmailEmailService> logger)
    {
        _email = config["Email:From"];
        _appPassword = config["Email:AppPassword"];
        _logger = logger;

        if (IsConfigured)
            _logger.LogInformation("Gmail email service initialized.");
        else
            _logger.LogWarning("Email is not configured. Verification will run in demo mode.");
    }

    public async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
    {
        if (!IsConfigured)
        {
            _logger.LogWarning("Email not configured. Demo mode - email not sent to {Email}", toEmail);
            return false;
        }

        try
        {
            using var smtpClient = new SmtpClient("smtp.gmail.com")
            {
                Port = 587,
                Credentials = new NetworkCredential(_email, _appPassword),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_email!, "LyraBank"),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };
            mailMessage.To.Add(toEmail);

            await smtpClient.SendMailAsync(mailMessage);
            _logger.LogInformation("Email sent to {Email}", toEmail);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
            return false;
        }
    }
}
