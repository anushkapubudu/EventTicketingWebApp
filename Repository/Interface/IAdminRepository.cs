using EventTicketingWebApp.Models;

namespace EventTicketingWebApp.Repository.Interface
{
    public interface IAdminRepository
    {
        int GetTotalUsers();
        int GetTotalEvents();
        int GetTotalTickets();
        decimal GetPlatformRevenue();
        List<UserDetails> GetUserReport();
        UserReportViewModel GetUserReportWithTotals();
    }
}
