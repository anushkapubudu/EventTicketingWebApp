using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace EventTicketingWebApp.Helpers
{
    public class EmailHelper
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailHelper> _logger;
        private readonly SmtpClient _smtpClient;

        public EmailHelper(IConfiguration configuration, ILogger<EmailHelper> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _smtpClient = CreateSmtpClient();
        }

        private SmtpClient CreateSmtpClient()
        {
            var emailSettings = _configuration.GetSection("EmailSettings");
            
            // MailTrap configuration
            var smtpClient = new SmtpClient
            {
                Host = emailSettings["SmtpServer"] ?? "sandbox.smtp.mailtrap.io",
                Port = int.Parse(emailSettings["SmtpPort"] ?? "2525"),
                EnableSsl = true,
                Credentials = new NetworkCredential(
                    emailSettings["SmtpUsername"] ?? "mailtrap_username",
                    emailSettings["SmtpPassword"] ?? "mailtrap_password"
                )
            };

            return smtpClient;
        }

        public async Task<bool> SendTicketEmailAsync(string toEmail, string customerName, List<TicketEmailData> tickets)
        {
            try
            {
                var emailSettings = _configuration.GetSection("EmailSettings");
                var fromEmail = emailSettings["FromEmail"] ?? "noreply@eventticketing.com";
                var fromName = emailSettings["FromName"] ?? "Event Ticketing System";

                using var mailMessage = new MailMessage();
                mailMessage.From = new MailAddress(fromEmail, fromName);
                mailMessage.To.Add(toEmail);
                mailMessage.Subject = $"Your Event Tickets - {tickets.FirstOrDefault()?.EventTitle}";
                mailMessage.IsBodyHtml = true;

                // Create HTML email body with embedded QR codes
                mailMessage.Body = CreateTicketEmailBodyWithQRCodes(customerName, tickets, mailMessage);

                // Attach PDF tickets
                foreach (var ticket in tickets)
                {
                    if (ticket.PdfBytes != null && ticket.PdfBytes.Length > 0)
                    {
                        var attachment = new Attachment(new MemoryStream(ticket.PdfBytes), 
                            $"Ticket_{ticket.TicketId}_{ticket.EventTitle.Replace(" ", "_")}.pdf", 
                            MediaTypeNames.Application.Pdf);
                        mailMessage.Attachments.Add(attachment);
                    }
                }

                await _smtpClient.SendMailAsync(mailMessage);
                _logger.LogInformation("Ticket email sent successfully to {Email}", toEmail);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send ticket email to {Email}", toEmail);
                return false;
            }
        }

        public async Task<bool> SendSimpleEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            try
            {
                var emailSettings = _configuration.GetSection("EmailSettings");
                var fromEmail = emailSettings["FromEmail"] ?? "noreply@eventticketing.com";
                var fromName = emailSettings["FromName"] ?? "Event Ticketing System";

                using var mailMessage = new MailMessage();
                mailMessage.From = new MailAddress(fromEmail, fromName);
                mailMessage.To.Add(toEmail);
                mailMessage.Subject = subject;
                mailMessage.IsBodyHtml = isHtml;
                mailMessage.Body = body;

                await _smtpClient.SendMailAsync(mailMessage);
                _logger.LogInformation("Email sent successfully to {Email}", toEmail);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", toEmail);
                return false;
            }
        }

        private string CreateTicketEmailBodyWithQRCodes(string customerName, List<TicketEmailData> tickets, MailMessage mailMessage)
        {
            var eventTitle = tickets.FirstOrDefault()?.EventTitle ?? "Event";
            var eventDate = tickets.FirstOrDefault()?.EventDate.ToString("MMMM dd, yyyy 'at' h:mm tt") ?? "";
            var venue = tickets.FirstOrDefault()?.Venue ?? "TBA";

            // Generate QR codes for each ticket and embed them as inline images
            var qrCodeImages = new List<string>();
            for (int i = 0; i < tickets.Count; i++)
            {
                var ticket = tickets[i];
                try
                {
                    // Generate QR code for this ticket
                    var ticketData = QrCodeHelper.GenerateTicketData(
                        ticket.TicketId,
                        ticket.EventTitle,
                        ticket.EventDate,
                        ticket.TicketType,
                        customerName
                    );
                    
                    var qrCodeBytes = QrCodeHelper.GenerateQrCode(ticketData, 150);
                    
                    // Create inline attachment for QR code
                    var qrAttachment = new Attachment(new MemoryStream(qrCodeBytes), $"qr_code_{i}.png", "image/png");
                    qrAttachment.ContentId = $"qr_code_{i}";
                    qrAttachment.ContentDisposition.Inline = true;
                    qrAttachment.ContentDisposition.DispositionType = DispositionTypeNames.Inline;
                    mailMessage.Attachments.Add(qrAttachment);
                    
                    qrCodeImages.Add($"<img src='cid:qr_code_{i}' alt='QR Code for Ticket {ticket.TicketNumber}' style='max-width: 150px; height: auto; border: 2px solid #3498db; border-radius: 8px; margin: 10px;' />");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error generating QR code for ticket {TicketId}", ticket.TicketId);
                    qrCodeImages.Add($"<div style='width: 150px; height: 150px; border: 2px dashed #ccc; display: flex; align-items: center; justify-content: center; margin: 10px;'>QR Code Error</div>");
                }
            }

            var qrCodesHtml = string.Join("", qrCodeImages);

            var htmlBody = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #2c3e50; color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; }}
        .content {{ background-color: #f8f9fa; padding: 30px; border-radius: 0 0 8px 8px; }}
        .ticket-info {{ background-color: white; padding: 20px; margin: 20px 0; border-radius: 8px; border-left: 4px solid #3498db; }}
        .footer {{ text-align: center; margin-top: 30px; color: #666; font-size: 12px; }}
        .qr-note {{ background-color: #e8f5e8; padding: 15px; border-radius: 5px; margin: 15px 0; border-left: 4px solid #27ae60; }}
        .qr-codes {{ text-align: center; margin: 20px 0; }}
        .ticket-details {{ display: flex; justify-content: space-between; align-items: center; margin: 10px 0; padding: 10px; background-color: #f8f9fa; border-radius: 5px; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🎫 Your Event Tickets</h1>
        </div>
        <div class='content'>
            <p>Dear {customerName},</p>
            
            <p>Thank you for your purchase! Your tickets for <strong>{eventTitle}</strong> have been confirmed.</p>
            
            <div class='ticket-info'>
                <h3>Event Details:</h3>
                <p><strong>Event:</strong> {eventTitle}</p>
                <p><strong>Date:</strong> {eventDate}</p>
                <p><strong>Venue:</strong> {venue}</p>
                <p><strong>Number of Tickets:</strong> {tickets.Count}</p>
            </div>

            <div class='qr-codes'>
                <h3>📱 Your QR Codes:</h3>
                <p>Scan these QR codes at the event entrance:</p>
                {qrCodesHtml}
            </div>

            <div class='qr-note'>
                <h4>📱 Important:</h4>
                <p>Your tickets are also attached as PDF files. Each ticket contains a unique QR code that will be scanned at the event entrance. Please keep these tickets safe and bring them with you to the event.</p>
            </div>

            <h3>Ticket Details:</h3>";

            foreach (var ticket in tickets)
            {
                htmlBody += $@"
            <div class='ticket-details'>
                <div>
                    <p><strong>Ticket ID:</strong> {ticket.TicketId}</p>
                    <p><strong>Ticket Number:</strong> {ticket.TicketNumber}</p>
                    <p><strong>Type:</strong> {ticket.TicketType}</p>
                    <p><strong>Price:</strong> ${ticket.Price:F2}</p>
                </div>
            </div>";
            }

            htmlBody += $@"
            <p>If you have any questions or need assistance, please don't hesitate to contact our support team.</p>
            
            <p>We look forward to seeing you at the event!</p>
            
            <p>Best regards,<br>
            Event Ticketing Team</p>
        </div>
        <div class='footer'>
            <p>This is an automated message. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";

            return htmlBody;
        }

        private string CreateTicketEmailBody(string customerName, List<TicketEmailData> tickets)
        {
            var eventTitle = tickets.FirstOrDefault()?.EventTitle ?? "Event";
            var eventDate = tickets.FirstOrDefault()?.EventDate.ToString("MMMM dd, yyyy 'at' h:mm tt") ?? "";
            var venue = tickets.FirstOrDefault()?.Venue ?? "TBA";

            var htmlBody = $@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <style>
        body {{ font-family: Arial, sans-serif; line-height: 1.6; color: #333; }}
        .container {{ max-width: 600px; margin: 0 auto; padding: 20px; }}
        .header {{ background-color: #2c3e50; color: white; padding: 20px; text-align: center; border-radius: 8px 8px 0 0; }}
        .content {{ background-color: #f8f9fa; padding: 30px; border-radius: 0 0 8px 8px; }}
        .ticket-info {{ background-color: white; padding: 20px; margin: 20px 0; border-radius: 8px; border-left: 4px solid #3498db; }}
        .footer {{ text-align: center; margin-top: 30px; color: #666; font-size: 12px; }}
        .qr-note {{ background-color: #e8f5e8; padding: 15px; border-radius: 5px; margin: 15px 0; border-left: 4px solid #27ae60; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>🎫 Your Event Tickets</h1>
        </div>
        <div class='content'>
            <p>Dear {customerName},</p>
            
            <p>Thank you for your purchase! Your tickets for <strong>{eventTitle}</strong> have been confirmed.</p>
            
            <div class='ticket-info'>
                <h3>Event Details:</h3>
                <p><strong>Event:</strong> {eventTitle}</p>
                <p><strong>Date:</strong> {eventDate}</p>
                <p><strong>Venue:</strong> {venue}</p>
                <p><strong>Number of Tickets:</strong> {tickets.Count}</p>
            </div>

            <div class='qr-note'>
                <h4>📱 Important:</h4>
                <p>Your tickets are attached as PDF files. Each ticket contains a unique QR code that will be scanned at the event entrance. Please keep these tickets safe and bring them with you to the event.</p>
            </div>

            <h3>Ticket Details:</h3>";

            foreach (var ticket in tickets)
            {
                htmlBody += $@"
            <div class='ticket-info'>
                <p><strong>Ticket ID:</strong> {ticket.TicketId}</p>
                <p><strong>Ticket Number:</strong> {ticket.TicketNumber}</p>
                <p><strong>Type:</strong> {ticket.TicketType}</p>
                <p><strong>Price:</strong> ${ticket.Price:F2}</p>
            </div>";
            }

            htmlBody += $@"
            <p>If you have any questions or need assistance, please don't hesitate to contact our support team.</p>
            
            <p>We look forward to seeing you at the event!</p>
            
            <p>Best regards,<br>
            Event Ticketing Team</p>
        </div>
        <div class='footer'>
            <p>This is an automated message. Please do not reply to this email.</p>
        </div>
    </div>
</body>
</html>";

            return htmlBody;
        }

        public void Dispose()
        {
            _smtpClient?.Dispose();
        }
    }

    public class TicketEmailData
    {
        public Guid TicketId { get; set; }
        public string TicketNumber { get; set; } = string.Empty;
        public string EventTitle { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string Venue { get; set; } = string.Empty;
        public string TicketType { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public byte[]? PdfBytes { get; set; }
    }
}
