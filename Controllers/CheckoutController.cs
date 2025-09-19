using Microsoft.AspNetCore.Mvc;
using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EventTicketingWebApp.Controllers
{
    [Route("Checkout")]
    public class CheckoutController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IPaymentService _paymentService;
        private readonly ILogger<CheckoutController> _logger;

        public CheckoutController(ApplicationDbContext context, IPaymentService paymentService, ILogger<CheckoutController> logger)
        {
            _context = context;
            _paymentService = paymentService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index(Guid eventId, Guid ticketTypeId, int quantity = 1)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
            {
                return RedirectToAction("Login", "Authentication");
            }

            var userGuid = Guid.Parse(userId);

            // Get event and ticket type details
            var eventDetails = await _context.Events
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(e => e.EventId == eventId);

            var ticketType = await _context.TicketTypes
                .FirstOrDefaultAsync(tt => tt.TicketTypeId == ticketTypeId);

            if (eventDetails == null || ticketType == null)
            {
                return NotFound();
            }

            // Get user details
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userGuid);

            var model = new CheckoutViewModel
            {
                EventId = eventId,
                EventTitle = eventDetails.Title,
                EventDate = eventDetails.Date.ToString("dddd, MMMM dd, yyyy"),
                EventVenue = eventDetails.Venue?.Name ?? "TBA",
                TicketTypeId = ticketTypeId,
                TicketTypeName = ticketType.Name,
                BasePrice = ticketType.Price,
                Quantity = quantity,
                AvailableQuantity = ticketType.AvailableQuantity,
                Subtotal = ticketType.Price * quantity,
                LoyaltyPointsBalance = user?.LoyaltyPointsBalance ?? 0,
                CustomerFirstName = user?.FirstName ?? "",
                CustomerLastName = user?.LastName ?? "",
                CustomerEmail = user?.Email ?? "",
                CustomerPhone = user?.PhoneNumber,
                TotalAmount = ticketType.Price * quantity
            };

            ViewData["Title"] = "Checkout - Event Ticketing System";
            ViewBag.UserId = userGuid;
            return View("Checkout", model);
        }

        [HttpPost]
        [Route("ValidatePromo")]
        public async Task<IActionResult> ValidatePromo([FromBody] PromoValidationRequest request)
        {
            try
            {
                if (request == null || string.IsNullOrEmpty(request.PromoCode))
                {
                    return Json(new PromoValidationResult
                    {
                        IsValid = false,
                        Message = "Invalid promo code"
                    });
                }
                var discount = await _context.PromotionalDiscounts
                    .FirstOrDefaultAsync(d => d.PromoCode == request.PromoCode.ToUpper() 
                        && d.ValidFrom <= DateTime.UtcNow 
                        && d.ValidTo >= DateTime.UtcNow);

                if (discount == null)
                {
                    return Json(new PromoValidationResult
                    {
                        IsValid = false,
                        Message = "Invalid promo code"
                    });
                }

                // Check usage limits
                var userUsageCount = await _context.DiscountUsages
                    .CountAsync(du => du.UserId == request.UserId && du.DiscountId == discount.DiscountId);

                if (userUsageCount >= discount.PerUserLimit)
                {
                    return Json(new PromoValidationResult
                    {
                        IsValid = false,
                        Message = "Promo code usage limit exceeded"
                    });
                }

                var totalUsageCount = await _context.DiscountUsages
                    .CountAsync(du => du.DiscountId == discount.DiscountId);

                if (totalUsageCount >= discount.TotalUsageLimit)
                {
                    return Json(new PromoValidationResult
                    {
                        IsValid = false,
                        Message = "Promo code has expired"
                    });
                }

                return Json(new PromoValidationResult
                {
                    IsValid = true,
                    Message = "Promo code applied successfully",
                    DiscountAmount = discount.Value,
                    DiscountId = discount.DiscountId
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating promo code");
                return Json(new PromoValidationResult
                {
                    IsValid = false,
                    Message = "Error validating promo code"
                });
            }
        }

        [HttpPost]
        [Route("Calculate")]
        public async Task<IActionResult> Calculate([FromBody] CheckoutCalculationRequest request)
        {
            try
            {
                if (request == null)
                {
                    return Json(new CheckoutCalculationResult
                    {
                        IsValid = false,
                        Message = "Request is null"
                    });
                }
                
                
                var ticketType = await _context.TicketTypes
                    .FirstOrDefaultAsync(tt => tt.TicketTypeId == request.TicketTypeId);

                if (ticketType == null)
                {
                    return Json(new CheckoutCalculationResult
                    {
                        IsValid = false,
                        Message = "Invalid ticket type"
                    });
                }

                // Validate quantity against available tickets
                if (request.Quantity > ticketType.AvailableQuantity)
                {
                    return Json(new CheckoutCalculationResult
                    {
                        IsValid = false,
                        Message = $"Only {ticketType.AvailableQuantity} tickets available"
                    });
                }

                if (request.Quantity <= 0)
                {
                    return Json(new CheckoutCalculationResult
                    {
                        IsValid = false,
                        Message = "Quantity must be at least 1"
                    });
                }

                // Get user's current loyalty points balance
                var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == request.UserId);
                var userLoyaltyBalance = user?.LoyaltyPointsBalance ?? 0;

                // Validate loyalty points usage
                if (request.LoyaltyPointsToUse > userLoyaltyBalance)
                {
                    return Json(new CheckoutCalculationResult
                    {
                        IsValid = false,
                        Message = $"You can only use up to {userLoyaltyBalance} loyalty points"
                    });
                }

                var subtotal = ticketType.Price * request.Quantity;
                var loyaltyDiscount = request.LoyaltyPointsToUse * 0.5m; // 2 points = 1 LKR (1 point = 0.50 LKR)
                var promoDiscount = 0m;

                // Validate and calculate promo discount if provided
                if (!string.IsNullOrEmpty(request.PromoCode))
                {
                    try
                    {
                        var discount = await _context.PromotionalDiscounts
                            .FirstOrDefaultAsync(d => d.PromoCode == request.PromoCode.ToUpper() 
                                && d.ValidFrom <= DateTime.UtcNow 
                                && d.ValidTo >= DateTime.UtcNow);

                        if (discount != null)
                        {
                            // Check usage limits
                            var userUsageCount = await _context.DiscountUsages
                                .CountAsync(du => du.UserId == request.UserId && du.DiscountId == discount.DiscountId);

                            var totalUsageCount = await _context.DiscountUsages
                                .CountAsync(du => du.DiscountId == discount.DiscountId);

                            if (userUsageCount < discount.PerUserLimit && totalUsageCount < discount.TotalUsageLimit)
                            {
                                promoDiscount = discount.Value;
                            }
                            else
                            {
                            }
                        }
                        else
                        {
                        }
                    }
                    catch (Exception ex)
                    {
                        // Continue without promo discount if validation fails
                    }
                }

                var totalAmount = subtotal - loyaltyDiscount - promoDiscount;

                return Json(new CheckoutCalculationResult
                {
                    Subtotal = subtotal,
                    LoyaltyDiscount = loyaltyDiscount,
                    PromoDiscount = promoDiscount,
                    TotalAmount = Math.Max(0, totalAmount),
                    IsValid = true,
                    Message = "Calculation completed"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating checkout totals");
                return Json(new CheckoutCalculationResult
                {
                    IsValid = false,
                    Message = $"Error calculating totals: {ex.Message}"
                });
            }
        }

        [HttpPost]
        [Route("ProcessPayment")]
        public async Task<IActionResult> ProcessPayment([FromBody] CheckoutViewModel model)
        {
            try
            {
                if (model == null)
                {
                    return Json(new { success = false, message = "Invalid payment data" });
                }
                

                var userId = HttpContext.Session.GetString("UserId");
                if (string.IsNullOrEmpty(userId))
                {
                    return Json(new { success = false, message = "User not authenticated" });
                }

                var userGuid = Guid.Parse(userId);

                // Validate quantity against available tickets
                var ticketType = await _context.TicketTypes.FirstOrDefaultAsync(tt => tt.TicketTypeId == model.TicketTypeId);
                if (ticketType == null)
                {
                    return Json(new { success = false, message = "Invalid ticket type" });
                }

                if (model.Quantity > ticketType.AvailableQuantity)
                {
                    return Json(new { success = false, message = $"Only {ticketType.AvailableQuantity} tickets available" });
                }

                if (model.Quantity <= 0)
                {
                    return Json(new { success = false, message = "Quantity must be at least 1" });
                }

                // Validate loyalty points usage before processing payment
                if (model.LoyaltyPointsToUse > 0)
                {
                    var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userGuid);
                    if (user == null || user.LoyaltyPointsBalance < model.LoyaltyPointsToUse)
                    {
                        return Json(new { success = false, message = "Insufficient loyalty points" });
                    }
                }

                // Get promo discount ID if promo code was used
                Guid? discountId = null;
                if (!string.IsNullOrEmpty(model.PromoCode) && model.PromoDiscount > 0)
                {
                    var discount = await _context.PromotionalDiscounts
                        .FirstOrDefaultAsync(d => d.PromoCode == model.PromoCode.ToUpper());
                    discountId = discount?.DiscountId;
                }

                var paymentRequest = new PaymentRequestModel
                {
                    UserId = Guid.Parse(userId),
                    EventId = model.EventId,
                    TicketTypeId = model.TicketTypeId,
                    Quantity = model.Quantity,
                    Subtotal = model.Subtotal,
                    DiscountAmount = model.PromoDiscount,
                    LoyaltyPointsUsed = model.LoyaltyPointsToUse,
                    TotalAmount = model.TotalAmount,
                    DiscountId = discountId,
                    CustomerFirstName = model.CustomerFirstName,
                    CustomerLastName = model.CustomerLastName,
                    CustomerEmail = model.CustomerEmail,
                    CustomerPhone = model.CustomerPhone,
                    CustomerAddress = model.CustomerAddress,
                    CustomerCity = model.CustomerCity,
                    EventTitle = model.EventTitle
                };

                var result = await _paymentService.InitiatePaymentAsync(paymentRequest);

                if (result.Success)
                {
                    return Json(new { 
                        success = true, 
                        paymentUrl = result.PaymentUrl,
                        formData = new {
                            merchantId = result.MerchantId,
                            returnUrl = result.ReturnUrl,
                            cancelUrl = result.CancelUrl,
                            notifyUrl = result.NotifyUrl,
                            firstName = result.FirstName,
                            lastName = result.LastName,
                            email = result.Email,
                            phone = result.Phone,
                            address = result.Address,
                            city = result.City,
                            country = result.Country,
                            orderId = result.OrderId,
                            items = result.Items,
                            currency = result.Currency,
                            amount = result.Amount,
                            hash = result.Hash
                        }
                    });
                }
                else
                {
                    return Json(new { success = false, message = result.Message });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment");
                return Json(new { success = false, message = $"Error processing payment: {ex.Message}" });
            }
        }
    }
}
