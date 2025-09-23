using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Models.ViewModels
{
    public class OrganizerDashboardViewModel
    {
        public int TotalEvents { get; set; }
        public int ActiveEvents { get; set; }
        public int DraftEvents { get; set; }
        public int CompletedEvents { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalTicketsSold { get; set; }
        public int TotalBookings { get; set; }
        public List<Event> RecentEvents { get; set; } = new List<Event>();
        public List<Event> UpcomingEvents { get; set; } = new List<Event>();
        public List<Event> PastEvents { get; set; } = new List<Event>();
    }
}
