using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;

namespace EventTicketingWebApp.Models.ViewModels
{
    public class EventReportViewModel
    {
        public IEnumerable<EventReportItem> Events { get; set; } = new List<EventReportItem>();
        public EventReportSummary Summary { get; set; } = new EventReportSummary();
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class EventReportItem
    {
        public Guid EventId { get; set; }
        public string EventName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
        public string VenueName { get; set; } = string.Empty;
        public string OrganizerName { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public EventStatus Status { get; set; }
        public int TotalTicketsAvailable { get; set; }
        public int TotalTicketsSold { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageTicketPrice { get; set; }
        public int UniqueCustomers { get; set; }
        public double OccupancyRate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? ModifiedAt { get; set; }
    }

    public class EventReportSummary
    {
        public int TotalEvents { get; set; }
        public int ActiveEvents { get; set; }
        public int CompletedEvents { get; set; }
        public int CancelledEvents { get; set; }
        public int TotalTicketsAvailable { get; set; }
        public int TotalTicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal AverageRevenuePerEvent { get; set; }
        public double OverallOccupancyRate { get; set; }
        public int TotalUniqueCustomers { get; set; }
        public int TotalBookings { get; set; }
        public Dictionary<string, int> EventsByCategory { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, int> EventsByVenue { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, decimal> RevenueByCategory { get; set; } = new Dictionary<string, decimal>();
        public Dictionary<string, decimal> RevenueByVenue { get; set; } = new Dictionary<string, decimal>();
        public List<TopPerformingEvent> TopPerformingEvents { get; set; } = new List<TopPerformingEvent>();
    }

    public class TopPerformingEvent
    {
        public string EventName { get; set; } = string.Empty;
        public string VenueName { get; set; } = string.Empty;
        public int TicketsSold { get; set; }
        public decimal Revenue { get; set; }
        public double OccupancyRate { get; set; }
    }
}
