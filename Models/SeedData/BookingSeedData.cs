namespace EventTicketingWebApp.Models.SeedData
{
    public class BookingSeedData
    {
        public string UserEmail { get; set; } = string.Empty;
        public string EventTitle { get; set; } = string.Empty;
        public string TicketTypeName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public int BookingDateOffset { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public int LoyaltyPointsUsed { get; set; }
        public int LoyaltyPointsDiscount { get; set; }
        public decimal TotalAmount { get; set; }
        public string PaymentStatus { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
