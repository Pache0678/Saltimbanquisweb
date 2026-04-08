using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace HopGalaxy.Api.Services;

public interface IEmailService
{
    Task<bool> SendPasswordResetAsync(string toEmail, string resetLink);
    Task<bool> SendBookingConfirmationAsync(string toEmail, object bookingDetails);
    Task<bool> SendContactEmailAsync(string name, string fromEmail, string center, string message);
}

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;
    private readonly IConfiguration _config;

    public EmailService(ILogger<EmailService> logger, IConfiguration config)
    {
        _logger = logger;
        _config = config;
    }

    private async Task<bool> SendEmailAsync(string toEmail, string subject, string body)
    {
        try
        {
            var host = _config["Mail:SmtpHost"] ?? "smtp.gmail.com";
            var port = int.Parse(_config["Mail:SmtpPort"] ?? "587");
            var user = _config["Mail:SmtpUser"] ?? "";
            var pass = _config["Mail:SmtpPass"] ?? "";
            var fromEmail = _config["Mail:FromEmail"] ?? user;
            var fromName = _config["Mail:FromName"] ?? "Hop Galaxy";

            if (pass == "PASSWORD_HERE" || string.IsNullOrEmpty(pass))
            {
                _logger.LogWarning("Email credentials are not configured. Simulating email to {ToEmail} with subject: {Subject}", toEmail, subject);
                return true;
            }

            var message = new MailMessage();
            message.From = new MailAddress(fromEmail, fromName);
            // If we are sending a contact form, we usually send it TO ourselves. Let's handle that properly.
            message.To.Add(new MailAddress(toEmail));
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true;

            using var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(user, pass),
                EnableSsl = true
            };

            await client.SendMailAsync(message);
            _logger.LogInformation("Real Email successfully sent to {ToEmail}", toEmail);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send real email to {ToEmail}", toEmail);
            return false;
        }
    }

    public Task<bool> SendPasswordResetAsync(string toEmail, string resetLink)
    {
        var body = $"<p>Haz clic en el siguiente enlace para recuperar tu contraseña:</p><p><a href='{resetLink}'>{resetLink}</a></p>";
        return SendEmailAsync(toEmail, "Recuperación de contraseña - Saltimbanquis club", body);
    }

    public Task<bool> SendBookingConfirmationAsync(string toEmail, object bookingDetails)
    {
        var body = $"<p>Tu reserva ha sido confirmada exitosamente. Aquí están los detalles:</p><p>{bookingDetails}</p>";
        return SendEmailAsync(toEmail, "Confirmación de Reserva - Saltimbanquis club", body);
    }

    public Task<bool> SendContactEmailAsync(string name, string fromEmail, string center, string message)
    {
        // Enviar al email configurado de la empresa (o el SMTP user) para leer los mensajes de contacto.
        var destination = _config["Mail:SmtpUser"];
        if (string.IsNullOrEmpty(destination)) destination = "info@saltimbanquisclub.com";

        var body = $"<h3>Nuevo Mensaje de Contacto</h3>" +
                   $"<p><strong>Nombre:</strong> {name}</p>" +
                   $"<p><strong>Email:</strong> {fromEmail}</p>" +
                   $"<p><strong>Centro de interés:</strong> {center}</p>" +
                   $"<p><strong>Mensaje:</strong></p>" +
                   $"<p>{message.Replace("\n", "<br>")}</p>";

        return SendEmailAsync(destination, $"Contacto de {name} ({center})", body);
    }
}
