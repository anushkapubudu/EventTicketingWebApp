using EventTicketingWebApp.Data;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Models.ViewModels;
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

        public async Task<SalesReportViewModel> GetSalesReportAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                // Get all successful bookings within the date range
                var bookings = await _context.Bookings
                    .Include(b => b.User)
                    .Include(b => b.Event)
                    .Include(b => b.TicketType)
                    .Include(b => b.PromotionalDiscount)
                    .Include(b => b.Transactions)
                    .Where(b => b.DeletedAt == null 
                        && b.PaymentStatus == PaymentStatus.Completed 
                        && b.Status == BookingStatus.Confirmed
                        && b.BookingDate >= startDate 
                        && b.BookingDate <= endDate)
                    .OrderByDescending(b => b.BookingDate)
                    .ToListAsync();

                var salesItems = bookings.Select(b => new SalesReportItem
                {
                    BookingId = b.BookingId,
                    CustomerName = $"{b.User.FirstName} {b.User.LastName}",
                    CustomerEmail = b.User.Email,
                    EventName = b.Event.Title,
                    TicketType = b.TicketType.Name,
                    Quantity = b.Quantity,
                    UnitPrice = b.TicketType.Price,
                    Subtotal = b.Subtotal,
                    DiscountAmount = b.DiscountAmount,
                    LoyaltyPointsUsed = b.LoyaltyPointsUsed,
                    LoyaltyPointsDiscount = b.LoyaltyPointsDiscount,
                    TotalAmount = b.TotalAmount,
                    BookingDate = b.BookingDate,
                    PaymentMethod = b.Transactions.FirstOrDefault()?.PaymentMethod.ToString() ?? "Unknown",
                    PromoCode = b.PromotionalDiscount?.PromoCode ?? ""
                }).ToList();

                // Calculate summary statistics
                var summary = new SalesReportSummary
                {
                    TotalBookings = bookings.Count,
                    TotalTicketsSold = bookings.Sum(b => b.Quantity),
                    TotalRevenue = bookings.Sum(b => b.TotalAmount),
                    TotalDiscounts = bookings.Sum(b => b.DiscountAmount + b.LoyaltyPointsDiscount),
                    NetRevenue = bookings.Sum(b => b.TotalAmount),
                    TotalLoyaltyPointsUsed = bookings.Sum(b => b.LoyaltyPointsUsed),
                    UniqueCustomers = bookings.Select(b => b.UserId).Distinct().Count(),
                    EventsWithSales = bookings.Select(b => b.EventId).Distinct().Count(),
                    AverageOrderValue = bookings.Any() ? bookings.Average(b => b.TotalAmount) : 0,
                    SalesByEvent = bookings.GroupBy(b => b.Event.Title)
                        .ToDictionary(g => g.Key, g => g.Sum(b => b.Quantity)),
                    RevenueByEvent = bookings.GroupBy(b => b.Event.Title)
                        .ToDictionary(g => g.Key, g => g.Sum(b => b.TotalAmount))
                };

                return new SalesReportViewModel
                {
                    Sales = salesItems,
                    Summary = summary,
                    StartDate = startDate,
                    EndDate = endDate
                };
            }
            catch (Exception ex)
            {
                // Log error and return empty report
                return new SalesReportViewModel
                {
                    Sales = new List<SalesReportItem>(),
                    Summary = new SalesReportSummary(),
                    StartDate = startDate,
                    EndDate = endDate
                };
            }
        }

        public async Task<EventReportViewModel> GetEventReportAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                // Get all events within the date range
                var events = await _context.Events
                    .Include(e => e.Category)
                    .Include(e => e.Venue)
                    .Include(e => e.Organizer)
                    .Include(e => e.TicketTypes)
                    .Where(e => e.DeletedAt == null && e.Date >= startDate && e.Date <= endDate)
                    .OrderByDescending(e => e.Date)
                    .ToListAsync();

                // Get all successful bookings for these events
                var eventIds = events.Select(e => e.EventId).ToList();
                var bookings = await _context.Bookings
                    .Where(b => b.DeletedAt == null 
                        && b.PaymentStatus == PaymentStatus.Completed 
                        && b.Status == BookingStatus.Confirmed
                        && eventIds.Contains(b.EventId))
                    .ToListAsync();

                var eventItems = events.Select(e => 
                {
                    var eventBookings = bookings.Where(b => b.EventId == e.EventId).ToList();
                    var totalTicketsAvailable = e.TicketTypes.Sum(t => t.TotalQuantity);
                    var totalTicketsSold = eventBookings.Sum(b => b.Quantity);
                    
                    return new EventReportItem
                    {
                        EventId = e.EventId,
                        EventName = e.Title,
                        Description = e.Description ?? "",
                        CategoryName = e.Category?.Name ?? "Unknown",
                        VenueName = e.Venue?.Name ?? "Unknown",
                        OrganizerName = $"{e.Organizer?.FirstName} {e.Organizer?.LastName}".Trim(),
                        EventDate = e.Date,
                        Status = e.Status,
                        TotalTicketsAvailable = totalTicketsAvailable,
                        TotalTicketsSold = totalTicketsSold,
                        TotalBookings = eventBookings.Count,
                        TotalRevenue = eventBookings.Sum(b => b.TotalAmount),
                        AverageTicketPrice = e.TicketTypes.Any() ? e.TicketTypes.Average(t => t.Price) : 0,
                        UniqueCustomers = eventBookings.Select(b => b.UserId).Distinct().Count(),
                        OccupancyRate = totalTicketsAvailable > 0 ? (double)totalTicketsSold / totalTicketsAvailable * 100 : 0,
                        CreatedAt = e.CreatedAt,
                        ModifiedAt = e.ModifiedAt
                    };
                }).ToList();

                // Calculate summary statistics
                var allBookings = bookings.ToList();
                var totalTicketsAvailable = events.Sum(e => e.TicketTypes.Sum(t => t.TotalQuantity));
                var totalTicketsSold = allBookings.Sum(b => b.Quantity);
                
                var summary = new EventReportSummary
                {
                    TotalEvents = events.Count,
                    ActiveEvents = events.Count(e => e.Status == EventStatus.Active),
                    CompletedEvents = events.Count(e => e.Status == EventStatus.Completed),
                    CancelledEvents = events.Count(e => e.Status == EventStatus.Cancelled),
                    TotalTicketsAvailable = totalTicketsAvailable,
                    TotalTicketsSold = totalTicketsSold,
                    TotalRevenue = allBookings.Sum(b => b.TotalAmount),
                    AverageRevenuePerEvent = events.Any() ? events.Average(e => 
                        bookings.Where(b => b.EventId == e.EventId).Sum(b => b.TotalAmount)) : 0,
                    OverallOccupancyRate = totalTicketsAvailable > 0 ? (double)totalTicketsSold / totalTicketsAvailable * 100 : 0,
                    TotalUniqueCustomers = allBookings.Select(b => b.UserId).Distinct().Count(),
                    TotalBookings = allBookings.Count,
                    EventsByCategory = events.GroupBy(e => e.Category?.Name ?? "Unknown")
                        .ToDictionary(g => g.Key, g => g.Count()),
                    EventsByVenue = events.GroupBy(e => e.Venue?.Name ?? "Unknown")
                        .ToDictionary(g => g.Key, g => g.Count()),
                    RevenueByCategory = events.GroupBy(e => e.Category?.Name ?? "Unknown")
                        .ToDictionary(g => g.Key, g => g.Sum(e => 
                            bookings.Where(b => b.EventId == e.EventId).Sum(b => b.TotalAmount))),
                    RevenueByVenue = events.GroupBy(e => e.Venue?.Name ?? "Unknown")
                        .ToDictionary(g => g.Key, g => g.Sum(e => 
                            bookings.Where(b => b.EventId == e.EventId).Sum(b => b.TotalAmount))),
                    TopPerformingEvents = events
                        .OrderByDescending(e => bookings.Where(b => b.EventId == e.EventId).Sum(b => b.TotalAmount))
                        .Take(5)
                        .Select(e => 
                        {
                            var eventBookings = bookings.Where(b => b.EventId == e.EventId).ToList();
                            var eventTicketsAvailable = e.TicketTypes.Sum(t => t.TotalQuantity);
                            var eventTicketsSold = eventBookings.Sum(b => b.Quantity);
                            
                            return new TopPerformingEvent
                            {
                                EventName = e.Title,
                                VenueName = e.Venue?.Name ?? "Unknown",
                                TicketsSold = eventTicketsSold,
                                Revenue = eventBookings.Sum(b => b.TotalAmount),
                                OccupancyRate = eventTicketsAvailable > 0 ? (double)eventTicketsSold / eventTicketsAvailable * 100 : 0
                            };
                        })
                        .ToList()
                };

                return new EventReportViewModel
                {
                    Events = eventItems,
                    Summary = summary,
                    StartDate = startDate,
                    EndDate = endDate
                };
            }
            catch (Exception ex)
            {
                // Log error and return empty report
                return new EventReportViewModel
                {
                    Events = new List<EventReportItem>(),
                    Summary = new EventReportSummary(),
                    StartDate = startDate,
                    EndDate = endDate
                };
            }
        }

    }
}
