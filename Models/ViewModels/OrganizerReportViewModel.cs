using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Models.ViewModels
{
    public class OrganizerReportViewModel
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public List<EventSalesReport> EventSales { get; set; } = new List<EventSalesReport>();
        public decimal TotalRevenue { get; set; }
        public int TotalTicketsSold { get; set; }
        public int TotalBookings { get; set; }
    }

    public class EventSalesReport
    {
        public Guid EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string VenueName { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int TicketsSold { get; set; }
        public int BookingsCount { get; set; }
        public List<TicketTypeSales> TicketTypeSales { get; set; } = new List<TicketTypeSales>();
    }

    public class TicketTypeSales
    {
        public string TicketTypeName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int SoldQuantity { get; set; }
        public decimal Revenue { get; set; }
    }
}
