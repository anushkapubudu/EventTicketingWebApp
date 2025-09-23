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
        private readonly ApplicationDbContext _context;
        private readonly IEmailService _emailService;

        public PaymentController(IPaymentService paymentService, ILogger<PaymentController> logger, PayHereHelper payHereHelper, ApplicationDbContext context, IEmailService emailService)
        {
            _paymentService = paymentService;
            _logger = logger;
            _payHereHelper = payHereHelper;
            _context = context;
            _emailService = emailService;
        }

        [HttpPost]
        public async Task<IActionResult> Notify([FromForm] PaymentCallbackModel callback)
        {
            try
            {
                var result = await _paymentService.ProcessCallbackAsync(callback);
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
                if (string.IsNullOrEmpty(order_id))
                {
                    return RedirectToAction("Index", "Home");
                }

                var existingBooking = await _context.Bookings
                    .FirstOrDefaultAsync(b => b.BookingId.ToString() == order_id);

                if (existingBooking == null)
                {
                    return RedirectToAction("Index", "Home");
                }

                if (existingBooking.PaymentStatus == PaymentStatus.Completed && existingBooking.Status == BookingStatus.Confirmed)
                {
                    TempData["SuccessMessage"] = "Payment already completed! Your tickets are available.";
                    return RedirectToAction("MyTickets", "Ticket");
                }

                var callback = new PaymentCallbackModel
                {
                    OrderId = order_id,
                    PaymentId = payment_id ?? $"PAYHERE_{DateTime.Now:yyyyMMddHHmmss}",
                    PayHereAmount = payhere_amount ?? existingBooking.TotalAmount.ToString("F2"),
                    PayHereCurrency = payhere_currency ?? "LKR",
                    StatusCode = "2",
                    Status = "2",
                    MerchantId = "PAYHERE_MERCHANT",
                    Md5Sig = md5sig ?? "PAYHERE_RETURN_SIGNATURE"
                };

                var result = await _paymentService.ProcessCallbackAsync(callback);

                if (result.Success)
                {
                    TempData["SuccessMessage"] = "Payment completed successfully! Your tickets have been confirmed.";
                    await Task.Delay(500);
                    return RedirectToAction("MyTickets", "Ticket");
                }
                else
                {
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

        [HttpGet]
        [Route("cancel")]
        public IActionResult Cancel()
        {
            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [Route("notify")]
        public async Task<IActionResult> Notify()
        {
            try
            {
                var formData = Request.Form;
                var orderId = formData["order_id"].FirstOrDefault();
                var paymentId = formData["payment_id"].FirstOrDefault();
                var amount = formData["payhere_amount"].FirstOrDefault();
                var currency = formData["payhere_currency"].FirstOrDefault();
                var statusCode = formData["status_code"].FirstOrDefault();
                var status = formData["status"].FirstOrDefault();
                var md5sig = formData["md5sig"].FirstOrDefault();

                if (string.IsNullOrEmpty(orderId))
                {
                    return StatusCode(400, "Invalid notification");
                }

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

                var result = await _paymentService.ProcessCallbackAsync(callback);
                return result.Success ? Ok("OK") : StatusCode(500, "Processing failed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment notification");
                return StatusCode(500, "Error processing notification");
            }
        }
    }
}