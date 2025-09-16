using Microsoft.AspNetCore.Mvc;
using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Helpers;

namespace EventTicketingWebApp.Controllers
{
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentController> _logger;

        public PaymentController(IPaymentService paymentService, ILogger<PaymentController> logger)
        {
            _paymentService = paymentService;
            _logger = logger;
        }


        [HttpPost]
        public async Task<IActionResult> Notify([FromForm] PaymentCallbackModel callback)
        {
            try
            {
                _logger.LogInformation("Received payment notification: {OrderId}, Status: {Status}", 
                    callback.OrderId, callback.Status);

                var result = await _paymentService.ProcessCallbackAsync(callback);

                if (result.Success)
                {
                    // Send confirmation email (implement email service)
                    // This will be handled by a background service
                }

                return Ok("OK");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment notification");
                return StatusCode(500, "Error processing notification");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Return(string order_id, string payment_id, string payhere_amount, 
            string payhere_currency, string status_code, string md5sig)
        {
            try
            {
                var callback = new PaymentCallbackModel
                {
                    OrderId = order_id,
                    PaymentId = payment_id,
                    PayHereAmount = payhere_amount,
                    PayHereCurrency = payhere_currency,
                    StatusCode = status_code,
                    Md5Sig = md5sig,
                    Status = status_code
                };

                var result = await _paymentService.ProcessCallbackAsync(callback);

                if (result.Success && result.PaymentStatus == PaymentStatus.Completed)
                {
                    TempData["SuccessMessage"] = "Payment completed successfully! Your tickets have been confirmed.";
                    return RedirectToAction("MyBookings", "Customer");
                }
                else
                {
                    TempData["ErrorMessage"] = "Payment failed. Please try again.";
                    return RedirectToAction("Index", "Checkout", new { 
                        eventId = Request.Query["eventId"], 
                        ticketTypeId = Request.Query["ticketTypeId"],
                        quantity = Request.Query["quantity"]
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment return");
                TempData["ErrorMessage"] = "An error occurred while processing your payment.";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public IActionResult Cancel()
        {
            TempData["InfoMessage"] = "Payment was cancelled. You can try again anytime.";
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public async Task<IActionResult> Status(string bookingId)
        {
            try
            {
                var result = await _paymentService.GetPaymentStatusAsync(bookingId);
                return Json(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting payment status for booking {BookingId}", bookingId);
                return Json(new { success = false, message = "Error getting payment status" });
            }
        }
    }
}
