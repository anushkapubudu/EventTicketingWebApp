using EventTicketingWebApp.Models;

namespace EventTicketingWebApp.Business.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentInitiationResult> InitiatePaymentAsync(PaymentRequestModel request);
        Task<PaymentCallbackResult> ProcessCallbackAsync(PaymentCallbackModel callback);
        Task<PaymentStatusResult> GetPaymentStatusAsync(string bookingId);
    }
}

