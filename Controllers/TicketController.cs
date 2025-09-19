using Microsoft.AspNetCore.Mvc;
using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;

namespace EventTicketingWebApp.Controllers
{
    [Route("Ticket")]
    public class TicketController : Controller
    {
        private readonly ICustomerService _customerService;
        private readonly ILogger<TicketController> _logger;

        public TicketController(ICustomerService customerService, ILogger<TicketController> logger)
        {
            _customerService = customerService;
            _logger = logger;
        }

        [HttpGet]
        [Route("MyTickets")]
        public async Task<IActionResult> MyTickets()
        {
            try
            {
                var userId = HttpContext.Session.GetString("UserId");
                var userRole = HttpContext.Session.GetString("UserRole");

                if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
                {
                    return RedirectToAction("Login", "Authentication");
                }

                var userGuid = Guid.Parse(userId);
                var currentDate = DateTime.UtcNow;

                var bookings = await _customerService.GetMyBookingsAsync(userGuid);
                var bookingsList = bookings.ToList(); // Convert to List to match view expectations



            // Separate upcoming and past tickets for filtering
            var upcomingBookings = bookingsList.Where(b => b.Event != null && b.Event.Date > currentDate).ToList();
            var pastBookings = bookingsList.Where(b => b.Event != null && b.Event.Date <= currentDate).ToList();

            ViewData["Title"] = "My Tickets - Event Ticketing System";
            ViewData["UpcomingBookings"] = upcomingBookings;
            ViewData["PastBookings"] = pastBookings;
            ViewData["CurrentDate"] = currentDate;
            
            return View(bookingsList);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving tickets for user");
                TempData["ErrorMessage"] = "An error occurred while retrieving your tickets. Please try again.";
                return RedirectToAction("Index", "Home");
            }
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

            var booking = await _customerService.GetBookingByIdAsync(bookingId, userGuid);

            if (booking == null)
            {
                return NotFound();
            }

            ViewData["Title"] = "Ticket Details - Event Ticketing System";
            return View(booking);
        }

        [Route("DownloadTicket/{ticketId}")]
        public async Task<IActionResult> DownloadTicket(string ticketId)
        {
            // Parse the ticket ID
            if (!Guid.TryParse(ticketId, out Guid ticketGuid))
            {
                return BadRequest("Invalid ticket ID format");
            }
            
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
            {
                return RedirectToAction("Login", "Authentication");
            }

            var userGuid = Guid.Parse(userId);

            var ticket = await _customerService.GetTicketByIdAsync(ticketGuid, userGuid);

            if (ticket == null)
            {
                return NotFound();
            }

            try
            {
                // Generate ticket data for QR code
                var ticketData = QrCodeHelper.GenerateTicketData(
                    ticket.TicketId,
                    ticket.TicketType.Event.Title,
                    ticket.TicketType.Event.Date,
                    ticket.TicketType.Name,
                    $"{ticket.Booking.User.FirstName} {ticket.Booking.User.LastName}"
                );

                // Generate QR code
                var qrCodeBytes = QrCodeHelper.GenerateQrCode(ticketData);

                // Prepare PDF data
                var pdfData = new TicketPdfData
                {
                    TicketId = ticket.TicketId,
                    BookingId = ticket.BookingId,
                    EventTitle = ticket.TicketType.Event.Title,
                    EventDate = ticket.TicketType.Event.Date,
                    Venue = ticket.TicketType.Event.Venue?.Name ?? "TBA",
                    TicketType = ticket.TicketType.Name,
                    Price = ticket.TicketType.Price,
                    CustomerName = $"{ticket.Booking.User.FirstName} {ticket.Booking.User.LastName}",
                    CustomerEmail = ticket.Booking.User.Email,
                    CustomerPhone = ticket.Booking.User.PhoneNumber ?? "N/A",
                    PurchaseDate = ticket.Booking.BookingDate
                };

                // Generate PDF
                var pdfBytes = PdfHelper.GenerateTicketPdf(pdfData, qrCodeBytes);

                // Return PDF file
                var fileName = $"Ticket_{ticket.TicketId}_{ticket.TicketType.Event.Title.Replace(" ", "_")}.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating ticket PDF for ticket {TicketId}", ticketGuid);
                TempData["ErrorMessage"] = "Error generating ticket. Please try again.";
                return RedirectToAction("MyTickets");
            }
        }




        [HttpGet]
        [Route("GetQRCode/{ticketId}")]
        public async Task<IActionResult> GetQRCode(string ticketId)
        {
            try
            {
                var userId = HttpContext.Session.GetString("UserId");
                var userRole = HttpContext.Session.GetString("UserRole");

                // Parse the ticket ID
                if (!Guid.TryParse(ticketId, out Guid ticketGuid))
                {
                    return BadRequest("Invalid ticket ID format");
                }

                if (string.IsNullOrEmpty(userId) || userRole != UserRole.Customer.ToString())
                {
                    return Unauthorized();
                }

                var userGuid = Guid.Parse(userId);

                var ticket = await _customerService.GetTicketByIdAsync(ticketGuid, userGuid);

                if (ticket == null)
                {
                    return NotFound("Ticket not found or access denied");
                }

                // Validate required data
                if (ticket.TicketType?.Event == null || ticket.Booking?.User == null)
                {
                    return StatusCode(500, "Missing ticket data");
                }

                // Generate ticket data for QR code
                var ticketData = QrCodeHelper.GenerateTicketData(
                    ticket.TicketId,
                    ticket.TicketType.Event.Title,
                    ticket.TicketType.Event.Date,
                    ticket.TicketType.Name,
                    $"{ticket.Booking.User.FirstName} {ticket.Booking.User.LastName}"
                );

                // Generate QR code
                var qrCodeBytes = QrCodeHelper.GenerateQrCode(ticketData, 200);

                return File(qrCodeBytes, "image/png");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating QR code for ticket {TicketId}", ticketId);
                return StatusCode(500, "Error generating QR code");
            }
        }





    }
}
