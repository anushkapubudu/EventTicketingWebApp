using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Helpers;

namespace EventTicketingWebApp.Business.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailHelper _emailHelper;
        private readonly ILogger<EmailService> _logger;

        public EmailService(EmailHelper emailHelper, ILogger<EmailService> logger)
        {
            _emailHelper = emailHelper;
            _logger = logger;
        }

        public async Task<bool> SendTicketEmailAsync(string toEmail, string customerName, List<TicketEmailData> tickets)
        {
            try
            {
                _logger.LogInformation("Sending ticket email to {Email} for {TicketCount} tickets", toEmail, tickets.Count);
                return await _emailHelper.SendTicketEmailAsync(toEmail, customerName, tickets);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in EmailService.SendTicketEmailAsync for {Email}", toEmail);
                return false;
            }
        }

        public async Task<bool> SendSimpleEmailAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            try
            {
                _logger.LogInformation("Sending simple email to {Email} with subject: {Subject}", toEmail, subject);
                return await _emailHelper.SendSimpleEmailAsync(toEmail, subject, body, isHtml);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in EmailService.SendSimpleEmailAsync for {Email}", toEmail);
                return false;
            }
        }
    }
}
