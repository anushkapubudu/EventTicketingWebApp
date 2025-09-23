using Microsoft.AspNetCore.Mvc;
using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Models;

namespace EventTicketingWebApp.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ICustomerService _customerService;
        private readonly ILogger<CustomerController> _logger;

        public CustomerController(ICustomerService customerService, ILogger<CustomerController> logger)
        {
            _customerService = customerService;
            _logger = logger;
        }

        // GET: /Customer/MyProfile
        [HttpGet]
        [Route("Customer/MyProfile")]
        public async Task<IActionResult> MyProfile()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
                return RedirectToAction("Login", "Authentication");

            ViewData["Title"] = "My Profile - ETicketing System";

            // Always fetch fresh data from database to ensure we have the latest information
            var customer = await _customerService.GetCustomerByIdAsync(Guid.Parse(userId));
            if (customer == null)
            {
                _logger.LogWarning("Customer not found for ID: {UserId}", userId);
                return NotFound();
            }

            // Update session with latest user information
            HttpContext.Session.SetString("UserFullName", $"{customer.FirstName} {customer.LastName}");
            HttpContext.Session.SetString("UserEmail", customer.Email);

            // Get user's bookings
            var allBookings = await _customerService.GetMyBookingsAsync(customer.UserId);
            var currentDate = DateTime.UtcNow;

            // Separate upcoming and past bookings based on event date and map to DTOs
            var upcomingBookings = allBookings
                .Where(b => b.Event?.Date > currentDate)
                .Select(b => new BookingSummary
                {
                    BookingId = b.BookingId,
                    EventTitle = b.Event?.Title ?? "Unknown Event",
                    EventDate = b.Event?.Date ?? DateTime.MinValue,
                    VenueName = b.Event?.Venue?.Name ?? "Unknown Venue",
                    TicketTypeName = b.TicketType?.Name ?? "Unknown Ticket Type",
                    Quantity = b.Quantity,
                    TotalAmount = b.TotalAmount,
                    EventBanner = b.Event?.EventBanner ?? ""
                })
                .ToList();

            var pastBookings = allBookings
                .Where(b => b.Event?.Date <= currentDate)
                .Select(b => new BookingSummary
                {
                    BookingId = b.BookingId,
                    EventTitle = b.Event?.Title ?? "Unknown Event",
                    EventDate = b.Event?.Date ?? DateTime.MinValue,
                    VenueName = b.Event?.Venue?.Name ?? "Unknown Venue",
                    TicketTypeName = b.TicketType?.Name ?? "Unknown Ticket Type",
                    Quantity = b.Quantity,
                    TotalAmount = b.TotalAmount,
                    EventBanner = b.Event?.EventBanner ?? ""
                })
                .ToList();

            // Get loyalty points history (last 10 transactions) and map to DTOs
            var loyaltyPointsHistory = customer.LoyaltyPointsTransactions
                .OrderByDescending(t => t.CreatedAt)
                .Take(10)
                .Select(t => new LoyaltyTransactionSummary
                {
                    Points = t.Points,
                    Description = t.Description,
                    CreatedAt = t.CreatedAt,
                    TransactionType = t.TransactionType.ToString()
                })
                .ToList();

            // Map to ViewModel
            var viewModel = new ProfileViewModel
            {
                Id = customer.UserId.ToString(),
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                Address = customer.OrganizationAddress ?? "No address provided",
                LoyaltyPoints = customer.LoyaltyPointsBalance.ToString(),
                CreatedAt = customer.CreatedAt,
                UpcomingBookings = upcomingBookings,
                PastBookings = pastBookings,
                LoyaltyPointsHistory = loyaltyPointsHistory
            };

            return View(viewModel);
        }

        // GET: /Customer/BookTicket
        [Route("Customer/BookTicket")]
        public IActionResult BookTicket(Guid eventId, Guid ticketTypeId)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
                return RedirectToAction("Login", "Authentication");

            ViewData["Title"] = "Book Ticket - ETicketing System";
            ViewBag.EventId = eventId;
            ViewBag.TicketTypeId = ticketTypeId;
            return View();
        }

        // POST: /Customer/BookTicket
        [HttpPost]
        [Route("Customer/BookTicket")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookTicket(Guid eventId, Guid ticketTypeId, int quantity)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
                return RedirectToAction("Login", "Authentication");

            if (quantity <= 0)
            {
                ModelState.AddModelError("", "Quantity must be at least 1.");
                ViewBag.EventId = eventId;
                ViewBag.TicketTypeId = ticketTypeId;
                return View();
            }

            var success = await _customerService.BookTicketAsync(Guid.Parse(userId), eventId, ticketTypeId, quantity);
            if (!success)
            {
                ModelState.AddModelError("", "Booking failed. Please check ticket availability.");
                ViewBag.EventId = eventId;
                ViewBag.TicketTypeId = ticketTypeId;
                return View();
            }

            TempData["SuccessMessage"] = "Tickets booked successfully!";
            return RedirectToAction("MyTickets");
        }

        // GET: /Customer/LoyaltyPoints
        [Route("Customer/LoyaltyPoints")]
        public async Task<IActionResult> LoyaltyPoints()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
                return RedirectToAction("Login", "Authentication");

            ViewData["Title"] = "My Loyalty Points - ETicketing System";

            var points = await _customerService.GetLoyaltyPointsAsync(Guid.Parse(userId));
            ViewBag.Points = points;
            return View();
        }

        // POST: /Customer/RedeemPoints
        [HttpPost]
        [Route("Customer/RedeemPoints")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RedeemPoints(int pointsToRedeem)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
                return RedirectToAction("Login", "Authentication");

            if (pointsToRedeem <= 0)
            {
                TempData["ErrorMessage"] = "Points must be greater than 0.";
                return RedirectToAction("LoyaltyPoints");
            }

            var success = await _customerService.RedeemLoyaltyPointsAsync(Guid.Parse(userId), pointsToRedeem);
            TempData[success ? "SuccessMessage" : "ErrorMessage"] =
                success ? $"{pointsToRedeem} points redeemed!" : "Not enough points to redeem.";

            return RedirectToAction("LoyaltyPoints");
        }

        // POST: /Customer/EditProfile
        [HttpPost]
        [Route("Customer/EditProfile")]
        [ActionName("EditProfile")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(ProfileViewModel model)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
            {
                return Json(new { success = false, message = "User not authenticated. Please log in again." });
            }

            if (!ModelState.IsValid)
            {
                
                // Return JSON error response for validation failures
                return Json(new { 
                    success = false, 
                    message = "Validation failed. Please check your input.",
                    errors = ModelState.Where(x => x.Value.Errors.Count > 0)
                        .ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray())
                });
            }

            try
            {
                // Update the customer information
                var customer = await _customerService.GetCustomerByIdAsync(Guid.Parse(userId));
                if (customer == null)
                {
                    _logger.LogWarning("Customer not found for ID: {UserId}", userId);
                    return Json(new { success = false, message = "Customer not found. Please try again." });
                }

                // Update customer details
                customer.FirstName = model.FirstName;
                customer.LastName = model.LastName;
                customer.Email = model.Email;
                customer.PhoneNumber = model.PhoneNumber;
                customer.OrganizationAddress = model.Address;
                customer.ModifiedAt = DateTime.UtcNow;

                // Save changes
                var success = await _customerService.UpdateProfileAsync(customer);
                
                if (success)
                {
                    // Update session variables with new user information
                    HttpContext.Session.SetString("UserFullName", $"{model.FirstName} {model.LastName}");
                    HttpContext.Session.SetString("UserEmail", model.Email);
                    
                    _logger.LogInformation("Profile updated successfully for user: {UserId}", userId);
                    
                    // Return JSON success response
                    return Json(new { 
                        success = true, 
                        message = "Profile updated successfully!",
                        userFullName = $"{model.FirstName} {model.LastName}",
                        userEmail = model.Email
                    });
                }
                else
                {
                    _logger.LogError("Failed to update profile for user: {UserId}", userId);
                    return Json(new { 
                        success = false, 
                        message = "Failed to update your profile. Please try again."
                    });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile for user: {UserId}", userId);
                return Json(new { 
                    success = false, 
                    message = "An error occurred while updating your profile. Please try again."
                });
            }

        }
    }
}
