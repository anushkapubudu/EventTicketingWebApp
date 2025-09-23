using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Models;
namespace EventTicketingWebApp.Controllers
{
    [Route("Booking")]
    public class BookingController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BookingController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ✅ Helper Method: Get current logged-in userId
        private Guid? GetCurrentUserId()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (Guid.TryParse(userIdStr, out var userId))
                return userId;
            return null;
        }

        // ✅ Helper Method: Enforce customer-only access
        private bool IsCustomer()
        {
            var userRole = HttpContext.Session.GetString("UserRole");
            return userRole == UserRole.Customer.ToString();
        }

        // GET: CustomerBookings
        public async Task<IActionResult> Index()
        {
            if (!IsCustomer()) return RedirectToAction("Login", "Authentication");

            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Authentication");

            // Only fetch bookings belonging to this user
            var myBookings = await _context.Bookings
                .Include(b => b.User)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();

            ViewData["Title"] = "My Bookings - ETicketing System";
            return View(myBookings);
        }

        // GET: CustomerBookings/Details/5
        public async Task<IActionResult> Details(Guid? id)
        {
            if (!IsCustomer() || id == null) return RedirectToAction("Login", "Authentication");

            var userId = GetCurrentUserId();
            var booking = await _context.Bookings
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.BookingId == id && b.UserId == userId);

            if (booking == null)
            {
                return NotFound(); // prevents viewing others' bookings
            }

            return View(booking);
        }

        // GET: CustomerBookings/Create
        public IActionResult Create()
        {
            if (!IsCustomer()) return RedirectToAction("Login", "Authentication");

            ViewData["Title"] = "Create Booking - ETicketing System";
            return View();
        }

        // POST: CustomerBookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookingDate,Subtotal,DiscountAmount,LoyaltyPointsUsed,LoyaltyPointsDiscount,TotalAmount,PaymentStatus,Status,DiscountId")] Booking booking)
        {
            if (!IsCustomer()) return RedirectToAction("Login", "Authentication");

            var userId = GetCurrentUserId();
            if (userId == null) return RedirectToAction("Login", "Authentication");

            if (ModelState.IsValid)
            {
                booking.BookingId = Guid.NewGuid();
                booking.UserId = userId.Value;
                booking.CreatedAt = DateTime.UtcNow;

                _context.Add(booking);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Booking created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewData["ErrorMessage"] = "Invalid booking data. Please review and try again.";
            return View(booking);
        }

        // GET: CustomerBookings/Edit/5
        public async Task<IActionResult> Edit(Guid? id)
        {
            if (!IsCustomer() || id == null) return RedirectToAction("Login", "Authentication");

            var userId = GetCurrentUserId();
            var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.BookingId == id && b.UserId == userId);

            if (booking == null) return NotFound();

            return View(booking);
        }

        // POST: CustomerBookings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, [Bind("BookingId,BookingDate,Subtotal,DiscountAmount,LoyaltyPointsUsed,LoyaltyPointsDiscount,TotalAmount,PaymentStatus,Status,DiscountId")] Booking booking)
        {
            if (!IsCustomer()) return RedirectToAction("Login", "Authentication");

            var userId = GetCurrentUserId();
            if (id != booking.BookingId || booking.UserId != userId)
            {
                return Unauthorized(); // prevent editing other users' bookings
            }

            if (ModelState.IsValid)
            {
                try
                {
                    booking.ModifiedAt = DateTime.UtcNow;
                    _context.Update(booking);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Booking updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.BookingId))
                        return NotFound();
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            ViewData["ErrorMessage"] = "Invalid data. Please review and try again.";
            return View(booking);
        }

        // GET: CustomerBookings/Delete/5
        public async Task<IActionResult> Delete(Guid? id)
        {
            if (!IsCustomer() || id == null) return RedirectToAction("Login", "Authentication");

            var userId = GetCurrentUserId();
            var booking = await _context.Bookings
                .Include(b => b.User)
                .FirstOrDefaultAsync(m => m.BookingId == id && m.UserId == userId);

            if (booking == null) return NotFound();

            return View(booking);
        }

        // POST: CustomerBookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            if (!IsCustomer()) return RedirectToAction("Login", "Authentication");

            var userId = GetCurrentUserId();
            var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.BookingId == id && b.UserId == userId);

            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Booking deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        private bool BookingExists(Guid id)
        {
            return _context.Bookings.Any(e => e.BookingId == id);
        }


        
    }
}
