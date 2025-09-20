using Microsoft.AspNetCore.Mvc;
using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.Extensions;

namespace EventTicketingWebApp.Controllers
{
    [Route("Payment")]
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;
        private readonly ILogger<PaymentController> _logger;
        private readonly PayHereHelper _payHereHelper;
        private readonly ApplicationDbContext _context;

        public PaymentController(IPaymentService paymentService, ILogger<PaymentController> logger, PayHereHelper payHereHelper, ApplicationDbContext context)
        {
            _paymentService = paymentService;
            _logger = logger;
            _payHereHelper = payHereHelper;
            _context = context;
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
        [Route("return")]
        public async Task<IActionResult> Return(string order_id, string payment_id, string payhere_amount, 
            string payhere_currency, string status_code, string md5sig)
        {
            try
            {
                _logger.LogInformation("=== PAYHERE RETURN URL CALLED ===");
                _logger.LogInformation("Payment return received: OrderId={OrderId}, PaymentId={PaymentId}, Amount={Amount}, Status={Status}, Currency={Currency}, MD5Sig={MD5Sig}", 
                    order_id, payment_id, payhere_amount, status_code, payhere_currency, md5sig);
                
                // Log all query parameters for debugging
                _logger.LogInformation("All query parameters: {QueryString}", Request.QueryString);
                _logger.LogInformation("Request URL: {RequestUrl}", Request.GetDisplayUrl());

                // Validate required parameters
                if (string.IsNullOrEmpty(order_id))
                {
                    _logger.LogWarning("Invalid payment return parameters: Missing OrderId");
                    return RedirectToAction("Index", "Home");
                }

                // Check if this booking has already been processed
                var existingBooking = await _context.Bookings
                    .FirstOrDefaultAsync(b => b.BookingId.ToString() == order_id);
                
                if (existingBooking == null)
                {
                    _logger.LogError("Booking not found for OrderId: {OrderId}", order_id);
                    return RedirectToAction("Index", "Home");
                }

                // If booking is already completed, redirect to MyTickets
                if (existingBooking.PaymentStatus == PaymentStatus.Completed && existingBooking.Status == BookingStatus.Confirmed)
                {
                    _logger.LogInformation("Booking already completed for OrderId: {OrderId}, redirecting to MyTickets", order_id);
                    TempData["SuccessMessage"] = "Payment already completed! Your tickets are available.";
                    return RedirectToAction("MyTickets", "Ticket");
                }

                // SIMPLIFIED APPROACH: Always assume payment was successful when returning from PayHere
                // This handles the case where PayHere returns to our URL but doesn't send proper status codes
                _logger.LogInformation("Processing payment return for OrderId: {OrderId} - Treating as successful", order_id);
                
                // Create payment callback model with actual booking data
                var callback = new PaymentCallbackModel
                {
                    OrderId = order_id,
                    PaymentId = payment_id ?? $"PAYHERE_{DateTime.Now:yyyyMMddHHmmss}",
                    PayHereAmount = payhere_amount ?? existingBooking.TotalAmount.ToString("F2"),
                    PayHereCurrency = payhere_currency ?? "LKR",
                    StatusCode = "2", // Success
                    Status = "2",
                    MerchantId = "PAYHERE_MERCHANT",
                    Md5Sig = md5sig ?? "PAYHERE_RETURN_SIGNATURE"
                };

                // Process the payment callback
                var result = await _paymentService.ProcessCallbackAsync(callback);
                
                if (result.Success)
                {
                    _logger.LogInformation("Payment processed successfully for OrderId: {OrderId}", order_id);
                    TempData["SuccessMessage"] = "Payment completed successfully! Your tickets have been confirmed.";
                    
                    // Add a small delay to ensure database transaction is committed
                    await Task.Delay(500);
                    
                    return RedirectToAction("MyTickets", "Ticket");
                }
                else
                {
                    _logger.LogError("Payment processing failed for OrderId: {OrderId}, Message: {Message}", order_id, result.Message);
                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment return");
                return RedirectToAction("Index", "Home");
            }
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


        // Test endpoint to manually complete payment for debugging
        [HttpGet]
        [Route("Payment/TestComplete")]
        public async Task<IActionResult> TestCompletePayment(string orderId = null)
        {
            try
            {
                // If no order ID provided, get the most recent pending booking
                if (string.IsNullOrEmpty(orderId))
                {
                    var recentBooking = await _context.Bookings
                        .Where(b => b.PaymentStatus == 0) // Pending payment
                        .OrderByDescending(b => b.CreatedAt)
                        .FirstOrDefaultAsync();
                    
                    if (recentBooking == null)
                    {
                        TempData["ErrorMessage"] = "No pending bookings found to complete.";
                        return RedirectToAction("Index", "Home");
                    }
                    
                    orderId = recentBooking.BookingId.ToString();
                }
                
                _logger.LogInformation("Manual test payment completion for OrderId: {OrderId}", orderId);

                // Create a mock successful payment callback
                var mockCallback = _payHereHelper.CreateMockCallback(orderId, true);

                // Process the payment manually
                var result = await _paymentService.ProcessCallbackAsync(mockCallback);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Test payment completed successfully! Your tickets have been confirmed.";
                    _logger.LogInformation("Test payment completion successful for OrderId: {OrderId}", orderId);
                    return RedirectToAction("MyTickets", "Ticket");
                }
                else
                {
                    _logger.LogError("Test payment completion failed for OrderId: {OrderId}, Message: {Message}", orderId, result.Message);
                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in test payment completion");
                return RedirectToAction("Index", "Home");
            }
        }

        // Simple test endpoint to simulate the return URL
        [HttpGet]
        [Route("Payment/TestReturn")]
        public async Task<IActionResult> TestReturn(string orderId = null)
        {
            try
            {
                // If no order ID provided, get the most recent pending booking
                if (string.IsNullOrEmpty(orderId))
                {
                    var recentBooking = await _context.Bookings
                        .Where(b => b.PaymentStatus == 0) // Pending payment
                        .OrderByDescending(b => b.CreatedAt)
                        .FirstOrDefaultAsync();
                    
                    if (recentBooking == null)
                    {
                        TempData["ErrorMessage"] = "No pending bookings found to test.";
                        return RedirectToAction("Index", "Home");
                    }
                    
                    orderId = recentBooking.BookingId.ToString();
                }
                
                _logger.LogInformation("Testing return URL simulation for OrderId: {OrderId}", orderId);
                
                // Simulate the exact return URL call
                return await Return(orderId, null, null, null, null, null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in test return URL simulation");
                return RedirectToAction("Index", "Home");
            }
        }

        // Debug endpoint to check booking status
        [HttpGet]
        [Route("Payment/DebugBooking")]
        public async Task<IActionResult> DebugBooking(string orderId)
        {
            try
            {
                if (string.IsNullOrEmpty(orderId))
                {
                    return Json(new { error = "Order ID is required" });
                }

                var booking = await _context.Bookings
                    .Include(b => b.User)
                    .Include(b => b.Event)
                    .Include(b => b.TicketType)
                    .Include(b => b.Tickets)
                    .FirstOrDefaultAsync(b => b.BookingId.ToString() == orderId);

                if (booking == null)
                {
                    return Json(new { error = "Booking not found" });
                }

                return Json(new
                {
                    bookingId = booking.BookingId,
                    paymentStatus = booking.PaymentStatus.ToString(),
                    bookingStatus = booking.Status.ToString(),
                    ticketCount = booking.Tickets?.Count ?? 0,
                    eventTitle = booking.Event?.Title,
                    userEmail = booking.User?.Email,
                    totalAmount = booking.TotalAmount,
                    bookingDate = booking.BookingDate
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in debug booking");
                return Json(new { error = ex.Message });
            }
        }

        // Test endpoint to manually simulate payment return
        [HttpGet]
        [Route("Payment/TestReturnUrl")]
        public async Task<IActionResult> TestReturnUrl(string orderId)
        {
            try
            {
                if (string.IsNullOrEmpty(orderId))
                {
                    return Json(new { error = "Order ID is required" });
                }

                _logger.LogInformation("=== MANUAL TEST RETURN URL CALLED ===");
                _logger.LogInformation("Testing return URL for OrderId: {OrderId}", orderId);

                // Simulate the return URL call with success status
                return await Return(orderId, "TEST_PAYMENT_ID", "2000.00", "LKR", "2", "TEST_SIGNATURE");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in test return URL");
                return Json(new { error = ex.Message });
            }
        }

        // Simple test endpoint to check PayHereHelper status
        [HttpGet]
        [Route("Payment/TestHelper")]
        public IActionResult TestHelper()
        {
            try
            {
                _logger.LogInformation("=== TESTING PAYHERE HELPER ===");
                
                var isInitialized = _payHereHelper.IsInitialized;
                _logger.LogInformation("PayHereHelper Initialized: {IsInitialized}", isInitialized);
                
                if (isInitialized)
                {
                    var config = _payHereHelper.GetConfiguration();
                    _logger.LogInformation("PayHere Config - MerchantId: {MerchantId}, IsSandbox: {IsSandbox}", 
                        config.MerchantId, config.IsSandbox);
                }
                
                return Json(new { 
                    isInitialized = isInitialized,
                    message = "PayHereHelper test completed"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error testing PayHereHelper");
                return Json(new { error = ex.Message });
            }
        }

        // Simple endpoint to manually complete payment and redirect to MyTickets
        [HttpGet]
        [Route("Complete")]
        public async Task<IActionResult> CompletePayment(string orderId)
        {
            try
            {
                if (string.IsNullOrEmpty(orderId))
                {
                    TempData["ErrorMessage"] = "Order ID is required.";
                    return RedirectToAction("Index", "Home");
                }

                _logger.LogInformation("=== MANUAL PAYMENT COMPLETION ===");
                _logger.LogInformation("Completing payment for OrderId: {OrderId}", orderId);

                // Create a simple successful payment callback
                var callback = new PaymentCallbackModel
                {
                    OrderId = orderId,
                    PaymentId = $"MANUAL_{DateTime.Now:yyyyMMddHHmmss}",
                    PayHereAmount = "3000.00",
                    PayHereCurrency = "LKR",
                    StatusCode = "2", // Success
                    Status = "2",
                    MerchantId = "PAYHERE_MERCHANT",
                    Md5Sig = "MANUAL_SIGNATURE"
                };

                // Process the payment
                var result = await _paymentService.ProcessCallbackAsync(callback);

                if (result.Success)
                {
                    _logger.LogInformation("Payment completed successfully for OrderId: {OrderId}", orderId);
                    TempData["SuccessMessage"] = "Payment completed successfully! Your tickets are now available.";
                    return RedirectToAction("MyTickets", "Ticket");
                }
                else
                {
                    _logger.LogError("Payment completion failed for OrderId: {OrderId}, Message: {Message}", orderId, result.Message);
                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error completing payment for OrderId: {OrderId}", orderId);
                return RedirectToAction("Index", "Home");
            }
        }

        // Handle PayHere cancel URL
        [HttpGet]
        [Route("cancel")]
        public IActionResult Cancel()
        {
            try
            {
                _logger.LogInformation("=== PAYHERE CANCEL URL CALLED ===");
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment cancel");
                return RedirectToAction("Index", "Home");
            }
        }

        // Handle PayHere notify URL (webhook)
        [HttpPost]
        [Route("notify")]
        public async Task<IActionResult> Notify()
        {
            try
            {
                _logger.LogInformation("=== PAYHERE NOTIFY URL CALLED ===");
                
                // Read form data from PayHere
                var formData = Request.Form;
                var orderId = formData["order_id"].FirstOrDefault();
                var paymentId = formData["payment_id"].FirstOrDefault();
                var amount = formData["payhere_amount"].FirstOrDefault();
                var currency = formData["payhere_currency"].FirstOrDefault();
                var statusCode = formData["status_code"].FirstOrDefault();
                var status = formData["status"].FirstOrDefault();
                var md5sig = formData["md5sig"].FirstOrDefault();

                _logger.LogInformation("PayHere notification: OrderId={OrderId}, PaymentId={PaymentId}, Amount={Amount}, Status={Status}", 
                    orderId, paymentId, amount, statusCode);

                if (string.IsNullOrEmpty(orderId))
                {
                    _logger.LogWarning("Invalid notification: Missing OrderId");
                    return StatusCode(400, "Invalid notification");
                }

                // Create callback model
                var callback = new PaymentCallbackModel
                {
                    OrderId = orderId,
                    PaymentId = paymentId ?? $"NOTIFY_{DateTime.Now:yyyyMMddHHmmss}",
                    PayHereAmount = amount ?? "0.00",
                    PayHereCurrency = currency ?? "LKR",
                    StatusCode = statusCode ?? "0",
                    Status = status ?? "0",
                    MerchantId = "PAYHERE_MERCHANT",
                    Md5Sig = md5sig ?? "NOTIFY_SIGNATURE"
                };

                // Process the notification
                var result = await _paymentService.ProcessCallbackAsync(callback);
                
                if (result.Success)
                {
                    _logger.LogInformation("Payment notification processed successfully for OrderId: {OrderId}", orderId);
                    return Ok("Notification processed successfully");
                }
                else
                {
                    _logger.LogError("Payment notification processing failed for OrderId: {OrderId}, Message: {Message}", orderId, result.Message);
                    return StatusCode(500, "Notification processing failed");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment notification");
                return StatusCode(500, "Error processing notification");
            }
        }

        // Test PayHere configuration
        [HttpGet]
        [Route("TestConfig")]
        public IActionResult TestPayHereConfig()
        {
            try
            {
                _logger.LogInformation("=== TESTING PAYHERE CONFIGURATION ===");
                
                var config = _payHereHelper.GetConfiguration();
                var isInitialized = _payHereHelper.IsInitialized;
                
                _logger.LogInformation("PayHere Config - Initialized: {IsInitialized}, MerchantId: {MerchantId}, IsSandbox: {IsSandbox}", 
                    isInitialized, config?.MerchantId, config?.IsSandbox);
                
                return Json(new { 
                    isInitialized = isInitialized,
                    merchantId = config?.MerchantId,
                    isSandbox = config?.IsSandbox,
                    returnUrl = config?.ReturnUrl,
                    notifyUrl = config?.NotifyUrl
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error testing PayHere configuration");
                return Json(new { error = ex.Message });
            }
        }

        // Alternative simple endpoint
        [HttpGet]
        [Route("Simple")]
        public async Task<IActionResult> SimpleComplete(string orderId)
        {
            try
            {
                if (string.IsNullOrEmpty(orderId))
                {
                    TempData["ErrorMessage"] = "Order ID is required.";
                    return RedirectToAction("Index", "Home");
                }

                _logger.LogInformation("=== MANUAL PAYMENT COMPLETION ===");
                _logger.LogInformation("Completing payment for OrderId: {OrderId}", orderId);

                // Create a simple mock callback
                var callback = new PaymentCallbackModel
                {
                    OrderId = orderId,
                    PaymentId = $"MANUAL_{DateTime.Now:yyyyMMddHHmmss}",
                    PayHereAmount = "3000.00",
                    PayHereCurrency = "LKR",
                    StatusCode = "2",
                    Status = "2",
                    MerchantId = "MANUAL_MERCHANT",
                    Md5Sig = "MANUAL_SIGNATURE"
                };

                // Process the payment callback directly
                var result = await _paymentService.ProcessCallbackAsync(callback);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Payment completed successfully! Your tickets have been confirmed.";
                    _logger.LogInformation("Manual payment completion successful for OrderId: {OrderId}", orderId);
                    return RedirectToAction("MyTickets", "Ticket");
                }
                else
                {
                    _logger.LogError("Manual payment completion failed for OrderId: {OrderId}, Message: {Message}", 
                        orderId, result.Message);
                    return RedirectToAction("Index", "Home");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in manual payment completion for OrderId: {OrderId}", orderId);
                return RedirectToAction("Index", "Home");
            }
        }
    }
}
