using EventTicketingWebApp.Models;

namespace EventTicketingWebApp.Business.Interfaces
{
    public interface IAdminService
    {
        DashboardViewModel GetDashboardSummary();
        UserReportViewModel GetUserReport();
    }
}
