using EventTicketingWebApp.Data;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace EventTicketingWebApp.Repository.Service
{
    public class AdminRepository : IAdminRepository
    {
        private readonly ApplicationDbContext _context;

        public AdminRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Count active, non-deleted users
        public int GetTotalUsers() =>
            _context.Users.Count(u => u.DeletedAt == null && u.IsActive);

        // Count non-deleted events
        public int GetTotalEvents() =>
            _context.Events.Count(e => e.DeletedAt == null);

        // Count confirmed, non-deleted tickets
        public int GetTotalTickets() =>
            _context.Tickets.Count(t => t.DeletedAt == null && t.Status == TicketStatus.Confirmed);

        // Sum TotalAmount from confirmed, completed bookings
        public decimal GetPlatformRevenue()
        {
            return _context.Bookings
                .Where(b => b.DeletedAt == null &&
                           b.Status == BookingStatus.Confirmed &&
                           b.PaymentStatus == PaymentStatus.Completed)
                .Sum(b => (decimal?)b.TotalAmount) ?? 0;
        }

        // User report with ticket counts
        public List<UserDetails> GetUserReport()
        {
            return _context.Users
                .Include(u => u.Bookings)
                .ThenInclude(b => b.Tickets)
                .Where(u => u.DeletedAt == null && u.IsActive)
                .Select(u => new UserDetails
                {
                    Id = u.UserId,  // Guid
                    Email = u.Email,
                    Role = u.Role.ToString(),
                    RegistrationDate = u.CreatedAt,
                    TicketsPurchased = u.Bookings
                        .Where(b => b.DeletedAt == null &&
                                   b.Status == BookingStatus.Confirmed &&
                                   b.PaymentStatus == PaymentStatus.Completed)
                        .Sum(b => b.Tickets.Count(t => t.DeletedAt == null && t.Status == TicketStatus.Confirmed))
                })
                .OrderBy(u => u.RegistrationDate)
                .ToList();
        }
        public UserReportViewModel GetUserReportWithTotals()
        {
            // Fetch users with their bookings+tickets in one query
            var users = _context.Users
                .Where(u => u.DeletedAt == null && u.IsActive)
                .Include(u => u.Bookings)
                    .ThenInclude(b => b.Tickets)
                .ToList(); // <--- Force query execution here (no aggregates in SQL)

            // Now all further operations happen in memory (LINQ-to-Objects)
            var userDetails = users
                .Select(u => new UserDetails
                {
                    Id = u.UserId,
                    Email = u.Email,
                    Role = u.Role.ToString(),
                    RegistrationDate = u.CreatedAt,
                    TicketsPurchased = u.Bookings
                        .Where(b => b.DeletedAt == null &&
                                    b.Status == BookingStatus.Confirmed &&
                                    b.PaymentStatus == PaymentStatus.Completed)
                        .SelectMany(b => b.Tickets)
                        .Count(t => t.DeletedAt == null && t.Status == TicketStatus.Confirmed)
                })
                .OrderBy(u => u.RegistrationDate)
                .ToList();

            return new UserReportViewModel
            {
                Users = userDetails,
                TotalUsers = userDetails.Count,
                TotalOrganizers = userDetails.Count(u => u.Role == UserRole.Organizer.ToString()),
                TotalCustomers = userDetails.Count(u => u.Role == UserRole.Customer.ToString())
            };
        }

    }
}
