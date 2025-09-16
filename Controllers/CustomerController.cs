using Microsoft.AspNetCore.Mvc;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using Microsoft.EntityFrameworkCore;

namespace EventTicketingWebApp.Controllers
{
    public class CustomerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<CustomerController> _logger;

        public CustomerController(ApplicationDbContext context, ILogger<CustomerController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> MyBookings()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
            {
                return RedirectToAction("Login", "Authentication");
            }

            var userGuid = Guid.Parse(userId);

            var bookings = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.TicketType)
                .Include(b => b.Tickets)
                .Include(b => b.Transactions)
                .Where(b => b.UserId == userGuid)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            ViewData["Title"] = "My Bookings - Event Ticketing System";
            return View(bookings);
        }

        public async Task<IActionResult> BookingDetail(Guid bookingId)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
            {
                return RedirectToAction("Login", "Authentication");
            }

            var userGuid = Guid.Parse(userId);

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.TicketType)
                .Include(b => b.Tickets)
                .Include(b => b.Transactions)
                .Include(b => b.PromotionalDiscount)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId && b.UserId == userGuid);

            if (booking == null)
            {
                return NotFound();
            }

            ViewData["Title"] = "Booking Details - Event Ticketing System";
            return View(booking);
        }

        public async Task<IActionResult> DownloadTicket(Guid ticketId)
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
            {
                return RedirectToAction("Login", "Authentication");
            }

            var userGuid = Guid.Parse(userId);

            var ticket = await _context.Tickets
                .Include(t => t.Booking)
                .Include(t => t.TicketType)
                .Include(t => t.TicketType.Event)
                .FirstOrDefaultAsync(t => t.TicketId == ticketId && t.Booking.UserId == userGuid);

            if (ticket == null)
            {
                return NotFound();
            }

            // Generate PDF ticket (implement PDF service)
            // For now, return a simple view
            return View("TicketPdf", ticket);
        }

        public IActionResult MyTickets()
        {
            // Check if user is logged in and is a customer
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
            {
                return RedirectToAction("Login", "Authentication");
            }

            ViewData["Title"] = "My Tickets - ETicketing System";
            return View();
        }

        public IActionResult MyProfile()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
            {
                return RedirectToAction("Login", "Authentication");
            }

            ViewData["Title"] = "My Profile - ETicketing System";
            return View();
        }
    }
}
