using Microsoft.EntityFrameworkCore;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;

namespace EventTicketingWebApp.Repository
{
    public class OrganizerRepository : IOrganizerRepository
    {
        private readonly ApplicationDbContext _context;

        public OrganizerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        // Event management
        public Event GetEventById(Guid eventId)
        {
            return _context.Events
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .FirstOrDefault(e => e.EventId == eventId);
        }

        public List<Event> GetEventsByOrganizer(Guid organizerId)
        {
            return _context.Events
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .Where(e => e.OrganizerId == organizerId)
                .OrderByDescending(e => e.Date) // Fixed: Date property
                .ToList();
        }

        public bool CreateEvent(Event eventObj)
        {
            try
            {
                _context.Events.Add(eventObj);
                return _context.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateEvent(Event eventObj)
        {
            try
            {
                _context.Events.Update(eventObj);
                return _context.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteEvent(Guid eventId)
        {
            try
            {
                var eventObj = _context.Events.Find(eventId);
                if (eventObj != null)
                {
                    _context.Events.Remove(eventObj);
                    return _context.SaveChanges() > 0;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public bool EventExists(Guid eventId)
        {
            return _context.Events.Any(e => e.EventId == eventId);
        }

        // User management
        public User GetUserById(Guid userId)
        {
            return _context.Users.Find(userId);
        }

        public bool UpdateUser(User user)
        {
            try
            {
                _context.Users.Update(user);
                return _context.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        // Reference data
        public List<EventCategory> GetAllCategories()
        {
            return _context.EventCategories.OrderBy(c => c.Name).ToList();
        }

        public List<EventVenue> GetAllVenues()
        {
            return _context.EventVenues.OrderBy(v => v.Name).ToList();
        }

        // Dashboard data
        public OrganizerDashboardViewModel GetDashboardData(Guid organizerId)
        {
            var organizer = GetUserById(organizerId);
            var events = GetEventsByOrganizer(organizerId);

            var totalTicketsSold = (from e in events
                                    join tt in _context.TicketTypes on e.EventId equals tt.EventId
                                    join t in _context.Tickets on tt.TicketTypeId equals t.TicketTypeId
                                    select t).Count();

            var totalRevenue = (from e in events
                                join tt in _context.TicketTypes on e.EventId equals tt.EventId
                                join t in _context.Tickets on tt.TicketTypeId equals t.TicketTypeId
                                join b in _context.Bookings on t.BookingId equals b.BookingId
                                select b.Subtotal).DefaultIfEmpty(0).Sum();

            var recentEvents = events.Take(5).Select(e => new EventSummary
            {
                EventId = e.EventId,
                Title = e.Title,
                EventDate = e.Date, // Fixed: Date property
                Status = e.Status.ToString(), // Convert enum to string
                CategoryName = e.Category?.Name ?? "",
                VenueName = e.Venue?.Name ?? "",
                TicketsSold = _context.Tickets
                    .Join(_context.TicketTypes, t => t.TicketTypeId, tt => tt.TicketTypeId, (t, tt) => new { t, tt })
                    .Where(x => x.tt.EventId == e.EventId)
                    .Count(),
                Revenue = _context.Tickets
                    .Join(_context.TicketTypes, t => t.TicketTypeId, tt => tt.TicketTypeId, (t, tt) => new { t, tt })
                    .Join(_context.Bookings, x => x.t.BookingId, b => b.BookingId, (x, b) => new { x, b })
                    .Where(x => x.x.tt.EventId == e.EventId)
                    .DefaultIfEmpty()
                    .Sum(x => x != null ? x.b.Subtotal : 0)
            }).ToList();

            return new OrganizerDashboardViewModel
            {
                OrganizerId = organizerId,
                OrganizerName = organizer?.FirstName + " " + organizer?.LastName,
                Email = organizer?.Email,
                TotalEvents = events.Count,
                ActiveEvents = events.Count(e => e.Status == EventStatus.Active), // Compare with enum value
                TotalTicketsSold = totalTicketsSold,
                TotalRevenue = totalRevenue,
                RecentEvents = recentEvents,
                MonthlyRevenues = GetMonthlyRevenue(organizerId, 6)
            };
        }

        public List<MonthlyRevenue> GetMonthlyRevenue(Guid organizerId, int months = 12)
        {
            var startDate = DateTime.Now.AddMonths(-months);
            var monthlyData = new List<MonthlyRevenue>();

            for (int i = 0; i < months; i++)
            {
                var monthStart = startDate.AddMonths(i);
                var monthEnd = monthStart.AddMonths(1);

                var revenue = (from e in _context.Events
                               where e.OrganizerId == organizerId && e.Date >= monthStart && e.Date < monthEnd // Fixed: Date property
                               join tt in _context.TicketTypes on e.EventId equals tt.EventId
                               join t in _context.Tickets on tt.TicketTypeId equals t.TicketTypeId
                               join b in _context.Bookings on t.BookingId equals b.BookingId
                               select b.Subtotal).DefaultIfEmpty(0).Sum();

                var ticketsSold = (from e in _context.Events
                                   where e.OrganizerId == organizerId && e.Date >= monthStart && e.Date < monthEnd // Fixed: Date property
                                   join tt in _context.TicketTypes on e.EventId equals tt.EventId
                                   join t in _context.Tickets on tt.TicketTypeId equals t.TicketTypeId
                                   select t).Count();

                monthlyData.Add(new MonthlyRevenue
                {
                    Month = monthStart.ToString("MMM yyyy"),
                    Revenue = revenue,
                    TicketsSold = ticketsSold
                });
            }

            return monthlyData;
        }

        // Report data
        public SalesReportData GetSalesReport(Guid organizerId, DateTime startDate, DateTime endDate, Guid? eventId)
        {
            var eventsQuery = _context.Events.Where(e => e.OrganizerId == organizerId);

            if (eventId.HasValue)
                eventsQuery = eventsQuery.Where(e => e.EventId == eventId.Value);

            var events = eventsQuery
                .Where(e => e.Date >= startDate && e.Date <= endDate) // Fixed: Date property
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .ToList();

            var eventSales = events.Select(e => new EventSalesData
            {
                EventId = e.EventId,
                EventTitle = e.Title,
                EventDate = e.Date, // Fixed: Date property
                CategoryName = e.Category?.Name ?? "",
                VenueName = e.Venue?.Name ?? "",
                TicketsSold = _context.Tickets
                    .Join(_context.TicketTypes, t => t.TicketTypeId, tt => tt.TicketTypeId, (t, tt) => new { t, tt })
                    .Where(x => x.tt.EventId == e.EventId)
                    .Count(),
                Revenue = _context.Tickets
                    .Join(_context.TicketTypes, t => t.TicketTypeId, tt => tt.TicketTypeId, (t, tt) => new { t, tt })
                    .Join(_context.Bookings, x => x.t.BookingId, b => b.BookingId, (x, b) => new { x, b })
                    .Where(x => x.x.tt.EventId == e.EventId)
                    .DefaultIfEmpty()
                    .Sum(x => x != null ? x.b.Subtotal : 0)
            }).ToList();

            var ticketTypeSales = (from e in events
                                   join tt in _context.TicketTypes on e.EventId equals tt.EventId
                                   join t in _context.Tickets on tt.TicketTypeId equals t.TicketTypeId
                                   join b in _context.Bookings on t.BookingId equals b.BookingId
                                   group new { tt, b } by new { tt.TicketTypeId, tt.Name, tt.Price, e.Title } into g
                                   select new TicketTypeSalesData
                                   {
                                       TicketTypeName = g.Key.Name,
                                       EventTitle = g.Key.Title,
                                       Price = g.Key.Price,
                                       QuantitySold = g.Count(),
                                       Revenue = g.Sum(x => x.b.Subtotal)
                                   }).ToList();

            return new SalesReportData
            {
                TotalRevenue = eventSales.Sum(e => e.Revenue),
                TotalTicketsSold = eventSales.Sum(e => e.TicketsSold),
                TotalEvents = events.Count,
                EventSales = eventSales,
                TicketTypeSales = ticketTypeSales
            };
        }

        public List<AttendeeReportData> GetAttendeeReport(Guid organizerId, DateTime startDate, DateTime endDate, Guid? eventId)
        {
            var query = from b in _context.Bookings
                        join u in _context.Users on b.UserId equals u.UserId
                        join t in _context.Tickets on b.BookingId equals t.BookingId
                        join tt in _context.TicketTypes on t.TicketTypeId equals tt.TicketTypeId
                        join e in _context.Events on tt.EventId equals e.EventId
                        where e.OrganizerId == organizerId &&
                              b.BookingDate >= startDate &&
                              b.BookingDate <= endDate
                        select new { b, u, t, tt, e };

            if (eventId.HasValue)
                query = query.Where(x => x.e.EventId == eventId.Value);

            return query.Select(x => new AttendeeReportData
            {
                BookingId = x.b.BookingId,
                UserName = x.u.FirstName + " " + x.u.LastName,
                Email = x.u.Email,
                EventTitle = x.e.Title,
                EventDate = x.e.Date, // Fixed: Date property
                BookingDate = x.b.BookingDate,
                TicketType = x.tt.Name,
                TicketQuantity = 1,
                AmountPaid = x.b.Subtotal
            }).OrderByDescending(x => x.BookingDate).ToList();
        }

        // Report management
        public bool CreateReport(Report report)
        {
            try
            {
                _context.Reports.Add(report);
                return _context.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public List<Report> GetReportsByOrganizer(Guid organizerId)
        {
            return _context.Reports
                .Where(r => r.GeneratedBy == organizerId)
                .OrderByDescending(r => r.GenerationDate)
                .ToList();
        }
    }
}