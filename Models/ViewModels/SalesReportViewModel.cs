using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Models
{
    public class SalesReportViewModel
    {
        public List<SalesReportItem> Sales { get; set; } = new List<SalesReportItem>();
        public SalesReportSummary Summary { get; set; } = new SalesReportSummary();
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }

    public class SalesReportItem
    {
        public Guid BookingId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string EventName { get; set; } = string.Empty;
        public string TicketType { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public int LoyaltyPointsUsed { get; set; }
        public decimal LoyaltyPointsDiscount { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime BookingDate { get; set; }
        public string PaymentMethod { get; set; } = string.Empty;
        public string PromoCode { get; set; } = string.Empty;
    }

    public class SalesReportSummary
    {
        public int TotalBookings { get; set; }
        public int TotalTicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalDiscounts { get; set; }
        public decimal NetRevenue { get; set; }
        public int TotalLoyaltyPointsUsed { get; set; }
        public int UniqueCustomers { get; set; }
        public int EventsWithSales { get; set; }
        public decimal AverageOrderValue { get; set; }
        public Dictionary<string, int> SalesByEvent { get; set; } = new Dictionary<string, int>();
        public Dictionary<string, decimal> RevenueByEvent { get; set; } = new Dictionary<string, decimal>();
    }
}
