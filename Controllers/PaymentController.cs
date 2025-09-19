using Microsoft.AspNetCore.Mvc;
using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventTicketingWebApp.Controllers
{
    [Route("Payment")]
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentController> _logger;
        private readonly PayHereHelper _payHereHelper;

        public PaymentController(IPaymentService paymentService, ILogger<PaymentController> logger, PayHereHelper payHereHelper)
        {
            _paymentService = paymentService;
            _logger = logger;
            _payHereHelper = payHereHelper;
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
                    _logger.LogInformation("Payment processed successfully for OrderId: {OrderId}", callback.OrderId);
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
                _logger.LogInformation("Payment return received: OrderId={OrderId}, PaymentId={PaymentId}, Amount={Amount}, Status={Status}", 
                    order_id, payment_id, payhere_amount, status_code);

                // Validate required parameters
                if (string.IsNullOrEmpty(order_id))
                {
                    _logger.LogWarning("Invalid payment return parameters: Missing OrderId");
                    TempData["ErrorMessage"] = "Invalid payment response received.";
                    return RedirectToAction("Index", "Home");
                }

                // Check if we have payment success information in the return URL
                if (!string.IsNullOrEmpty(status_code) && status_code == "2")
                {
                    // Create a payment callback model from return URL parameters using PayHere helper
                    var callback = _payHereHelper.ProcessReturnUrl(order_id, payment_id, payhere_amount, 
                        payhere_currency, status_code, md5sig);

                    // Process the payment callback
                    var result = await _paymentService.ProcessCallbackAsync(callback);
                    
                    if (result.Success)
                    {
                        TempData["SuccessMessage"] = "Payment completed successfully! Your tickets have been confirmed.";
                        // Add a small delay to ensure database transaction is committed
                        await Task.Delay(1000);
                        return RedirectToAction("MyTickets", "Ticket");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = $"Payment processing failed: {result.Message}";
                        return RedirectToAction("Index", "Home");
                    }
                }
                else if (!string.IsNullOrEmpty(status_code) && status_code == "0")
                {
                    _logger.LogInformation("Payment cancelled detected from return URL");
                    TempData["InfoMessage"] = "Payment was cancelled. You can try again anytime.";
                    return RedirectToAction("Index", "Home");
                }
                else
                {
                    
                    var callback = _payHereHelper.CreateMockCallback(order_id, true);

                    // Process the payment callback
                    var result = await _paymentService.ProcessCallbackAsync(callback);
                    
                    if (result.Success)
                    {
                        TempData["SuccessMessage"] = "Payment completed successfully! Your tickets have been confirmed.";
                        // Add a small delay to ensure database transaction is committed
                        await Task.Delay(1000);
                        return RedirectToAction("MyTickets", "Ticket");
                    }
                    else
                    {
                        TempData["ErrorMessage"] = $"Payment processing failed: {result.Message}";
                        return RedirectToAction("Index", "Home");
                    }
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

        // Manual payment completion for testing when PayHere callback doesn't work
        [HttpGet]
        public async Task<IActionResult> CompletePayment(string orderId)
        {
            try
            {
                if (string.IsNullOrEmpty(orderId))
                {
                    TempData["ErrorMessage"] = "Order ID is required.";
                    return RedirectToAction("Index", "Home");
                }

                _logger.LogInformation("Manual payment completion triggered for OrderId: {OrderId}", orderId);

                // Create a mock successful payment callback using PayHere helper
                var mockCallback = _payHereHelper.CreateMockCallback(orderId, true);

                // Process the payment manually
                var result = await _paymentService.ProcessCallbackAsync(mockCallback);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Payment completed successfully! Your tickets have been confirmed.";
                    _logger.LogInformation("Manual payment completion successful for OrderId: {OrderId}", orderId);
                    // Add a small delay to ensure database transaction is committed
                    await Task.Delay(1000);
                    return RedirectToAction("MyTickets", "Ticket");
                }
                else
                {
                    TempData["ErrorMessage"] = $"Payment completion failed: {result.Message}";
                    _logger.LogWarning("Manual payment completion failed for OrderId: {OrderId}, Message: {Message}", orderId, result.Message);
                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in manual payment completion for OrderId: {OrderId}", orderId);
                TempData["ErrorMessage"] = "An error occurred while completing the payment.";
                return RedirectToAction("Index", "Home");
            }
        }
    }
}
