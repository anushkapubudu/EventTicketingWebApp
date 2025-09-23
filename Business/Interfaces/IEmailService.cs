using EventTicketingWebApp.Helpers;

namespace EventTicketingWebApp.Business.Interfaces
{
    public interface IEmailService
    {
        Task<bool> SendTicketEmailAsync(string toEmail, string customerName, List<TicketEmailData> tickets);
        Task<bool> SendSimpleEmailAsync(string toEmail, string subject, string body, bool isHtml = true);
    }
}
