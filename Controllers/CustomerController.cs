using Microsoft.AspNetCore.Mvc;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using Microsoft.EntityFrameworkCore;
using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data.Entities;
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

        // GET: /Customer/MyTickets
        public async Task<IActionResult> MyTickets()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
                return RedirectToAction("Login", "Authentication");

            ViewData["Title"] = "My Tickets - ETicketing System";

            var tickets = await _customerService.GetMyTicketsAsync(Guid.Parse(userId));
            // Map List<Ticket> to List<TicketViewModel>
            var ticketViewModels = tickets.Select(t => new EventTicketingWebApp.Models.TicketViewModel
            {
                TicketID = (int)(t.TicketId.GetHashCode()), // Convert Guid to int for TicketID property
                EventName = t.TicketType.Event.Title, // Use 'Title' instead of 'Name'
                Organizer = t.TicketType.Event.Organizer?.Username ?? "", // Use Organizer.Username
                EventDate = t.TicketType.Event.Date, // Assuming 'Date' exists
                Venue = t.TicketType.Event.Venue?.Name ?? "", // Use Venue.Name
                SeatNumber = "", // 'SeatNumber' not found, set to empty or fetch from elsewhere
                Status = t.Status.ToString(),
                Quantity = 1, // Assuming one ticket per entity
                SpecialNotes = t.TicketType.Event.Description, // Use 'Description' instead of 'SpecialNotes'
                AttendeeName = t.Booking.User.FirstName + " " + t.Booking.User.LastName, // Use FirstName + LastName
                BookingID = t.Booking.BookingId.GetHashCode(), // Convert Guid to int using GetHashCode
                TotalAmount = t.Booking.TotalAmount, // Use 'TotalAmountoriginal'
            }).ToList();

            return View(ticketViewModels);
        }


        // GET: /Customer/MyProfile
        public async Task<IActionResult> MyProfile()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
                return RedirectToAction("Login", "Authentication");

            ViewData["Title"] = "My Profile - ETicketing System";

            var customer = await _customerService.GetCustomerByIdAsync(Guid.Parse(userId));
            if (customer == null)
            {
                _logger.LogWarning("Customer not found for ID: {UserId}", userId);
                return NotFound();
            }

            // Map to ViewModel
            var viewModel = new ProfileViewModel
            {
                Id = customer.UserId.ToString(),
                FirstName = customer.FirstName,
                LastName = customer.LastName,
                Email = customer.Email,
                PhoneNumber = customer.PhoneNumber,
                
            };

            return View(viewModel);
        }

        // POST: /Customer/MyProfile
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MyProfile(User model)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
                return RedirectToAction("Login", "Authentication");

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid profile model submitted by user: {UserId}", userId);
                return View(model);
            }

            model.UserId = Guid.Parse(userId); // Ensure ID can't be tampered with

            var updated = await _customerService.UpdateProfileAsync(model);
            if (!updated)
            {
                ModelState.AddModelError("", "Profile update failed. Please try again.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Profile updated successfully!";
            return RedirectToAction("MyProfile");
        }

        // GET: /Customer/BookTicket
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
    }
}
