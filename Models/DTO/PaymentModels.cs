using EventTicketingWebApp.Helpers;

namespace EventTicketingWebApp.Models
{
    public class PaymentRequestModel
    {
        public Guid UserId { get; set; }
        public Guid EventId { get; set; }
        public Guid TicketTypeId { get; set; }
        public int Quantity { get; set; }
        public decimal Subtotal { get; set; }
        public decimal DiscountAmount { get; set; }
        public int LoyaltyPointsUsed { get; set; }
        public decimal TotalAmount { get; set; }
        public Guid? DiscountId { get; set; }
        public string CustomerFirstName { get; set; } = string.Empty;
        public string CustomerLastName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string? CustomerPhone { get; set; }
        public string? CustomerAddress { get; set; }
        public string? CustomerCity { get; set; }
        public string EventTitle { get; set; } = string.Empty;
    }

    public class PaymentCallbackModel
    {
        public string MerchantId { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string PaymentId { get; set; } = string.Empty;
        public string PayHereAmount { get; set; } = string.Empty;
        public string PayHereCurrency { get; set; } = string.Empty;
        public string StatusCode { get; set; } = string.Empty;
        public string Md5Sig { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }

    public class PaymentInitiationResult
    {
        public bool Success { get; set; }
        public Guid? BookingId { get; set; }
        public string? PaymentUrl { get; set; }
        public string Message { get; set; } = string.Empty;
        
        // PayHere form data
        public string? MerchantId { get; set; }
        public string? ReturnUrl { get; set; }
        public string? CancelUrl { get; set; }
        public string? NotifyUrl { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }
        public string? OrderId { get; set; }
        public string? Items { get; set; }
        public string? Currency { get; set; }
        public string? Amount { get; set; }
        public string? Hash { get; set; }
    }

    public class PaymentCallbackResult
    {
        public bool Success { get; set; }
        public Guid? BookingId { get; set; }
        public PaymentStatus? PaymentStatus { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class PaymentStatusResult
    {
        public bool Success { get; set; }
        public PaymentStatus? PaymentStatus { get; set; }
        public BookingStatus? BookingStatus { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
