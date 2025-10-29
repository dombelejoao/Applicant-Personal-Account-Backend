
using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.Configuration;

namespace Shared.Infrastructure.Email;

public sealed class SmtpEmailSender(IConfiguration cfg) : IEmailSender
{
    public async Task SendAsync(string to, string subject, string body, CancellationToken ct = default)
    {
        using var client = new SmtpClient(cfg["Smtp:Host"], int.Parse(cfg["Smtp:Port"] ?? "25"));
        if (!string.IsNullOrWhiteSpace(cfg["Smtp:User"]))
            client.Credentials = new NetworkCredential(cfg["Smtp:User"], cfg["Smtp:Pass"]);
        using var msg = new MailMessage(cfg["Smtp:From"] ?? "no-reply@local", to, subject, body) { IsBodyHtml = true };
        await client.SendMailAsync(msg);
    }
}

