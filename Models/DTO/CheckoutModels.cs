namespace EventTicketingWebApp.Models
{
    public class CheckoutViewModel
    {
        public Guid EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public string EventDate { get; set; } = string.Empty;
        public string EventVenue { get; set; } = string.Empty;
        public Guid TicketTypeId { get; set; }
        public string TicketTypeName { get; set; } = string.Empty;
        public decimal BasePrice { get; set; }
        public int Quantity { get; set; }
        public int AvailableQuantity { get; set; }
        public decimal Subtotal { get; set; }
        public int LoyaltyPointsBalance { get; set; }
        public int LoyaltyPointsToUse { get; set; }
        public decimal LoyaltyDiscount { get; set; }
        public string? PromoCode { get; set; }
        public decimal PromoDiscount { get; set; }
        public decimal TotalAmount { get; set; }
        public string CustomerFirstName { get; set; } = string.Empty;
        public string CustomerLastName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public string? CustomerAddress { get; set; }
        public string? CustomerCity { get; set; }
    }

    public class PromoValidationRequest
    {
        public string PromoCode { get; set; } = string.Empty;
        public Guid EventId { get; set; }
        public Guid UserId { get; set; }
        public decimal Subtotal { get; set; }
    }

    public class PromoValidationResult
    {
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
        public decimal DiscountAmount { get; set; }
        public Guid? DiscountId { get; set; }
    }

    public class CheckoutCalculationRequest
    {
        public Guid EventId { get; set; }
        public Guid TicketTypeId { get; set; }
        public int Quantity { get; set; }
        public int LoyaltyPointsToUse { get; set; }
        public string? PromoCode { get; set; }
        public Guid UserId { get; set; }
    }

    public class CheckoutCalculationResult
    {
        public decimal Subtotal { get; set; }
        public decimal LoyaltyDiscount { get; set; }
        public decimal PromoDiscount { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsValid { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}

