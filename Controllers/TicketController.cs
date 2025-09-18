using Microsoft.AspNetCore.Mvc;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using Microsoft.EntityFrameworkCore;

namespace EventTicketingWebApp.Controllers
{
    public class TicketController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<TicketController> _logger;

        public TicketController(ApplicationDbContext context, ILogger<TicketController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IActionResult> MyTickets()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
            {
                return RedirectToAction("Login", "Authentication");
            }

            var userGuid = Guid.Parse(userId);
            var currentDate = DateTime.UtcNow;

            var bookings = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.TicketType)
                .Include(b => b.Tickets)
                .Include(b => b.Transactions)
                .Where(b => b.UserId == userGuid && b.PaymentStatus == PaymentStatus.Completed && b.Status == BookingStatus.Confirmed)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            // Separate upcoming and past tickets for filtering
            var upcomingBookings = bookings.Where(b => b.Event != null && b.Event.Date > currentDate).ToList();
            var pastBookings = bookings.Where(b => b.Event != null && b.Event.Date <= currentDate).ToList();

            ViewData["Title"] = "My Tickets - Event Ticketing System";
            ViewData["UpcomingBookings"] = upcomingBookings;
            ViewData["PastBookings"] = pastBookings;
            ViewData["CurrentDate"] = currentDate;
            
            return View(bookings);
        }

        public async Task<IActionResult> TicketDetail(Guid bookingId)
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

            ViewData["Title"] = "Ticket Details - Event Ticketing System";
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
    }
}
