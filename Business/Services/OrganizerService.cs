using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Models.ViewModels;
using EventTicketingWebApp.Repository.Interface;
using Microsoft.Extensions.Logging;
using EventTicketingWebApp.Helpers;

namespace EventTicketingWebApp.Business.Services
{
    public class OrganizerService : IOrganizerService
    {
        private readonly IEventRepository _eventRepository;
        private readonly IUserRepository _userRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly ILogger<OrganizerService> _logger;

        public OrganizerService(
            IEventRepository eventRepository,
            IUserRepository userRepository,
            IBookingRepository bookingRepository,
            ILogger<OrganizerService> logger)
        {
            _eventRepository = eventRepository;
            _userRepository = userRepository;
            _bookingRepository = bookingRepository;
            _logger = logger;
        }

        public async Task<OrganizerDashboardViewModel> GetDashboardStatsAsync(Guid organizerId)
        {
            try
            {
                var events = await _eventRepository.GetOrganizerEventsAsync(organizerId);
                var bookings = await _bookingRepository.GetBookingsByOrganizerAsync(organizerId);

                var dashboard = new OrganizerDashboardViewModel
                {
                    TotalEvents = events.Count,
                    ActiveEvents = events.Count(e => e.Status == EventStatus.Active),
                    DraftEvents = events.Count(e => e.Status == EventStatus.Draft),
                    CompletedEvents = events.Count(e => e.Status == EventStatus.Completed),
                    TotalBookings = bookings.Count,
                    RecentEvents = events.OrderByDescending(e => e.CreatedAt).Take(5).ToList(),
                    UpcomingEvents = events.Where(e => e.Date > DateTime.Now && e.Status == EventStatus.Published)
                                          .OrderBy(e => e.Date).Take(5).ToList(),
                    PastEvents = events.Where(e => e.Date <= DateTime.Now)
                                      .OrderByDescending(e => e.Date).Take(5).ToList()
                };

                // Calculate revenue and tickets sold
                foreach (var booking in bookings.Where(b => b.Status == BookingStatus.Confirmed))
                {
                    dashboard.TotalRevenue += booking.TotalAmount;
                    dashboard.TotalTicketsSold += booking.Quantity;
                }

                return dashboard;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting dashboard stats for organizer {OrganizerId}", organizerId);
                throw;
            }
        }

        public async Task<List<Event>> GetOrganizerEventsAsync(Guid organizerId)
        {
            return await _eventRepository.GetOrganizerEventsAsync(organizerId);
        }

        public async Task<bool> CreateEventWithTicketTypesAsync(Event eventEntity, List<TicketType> ticketTypes)
        {
            try
            {
                await _eventRepository.AddEventAsync(eventEntity);
                
                foreach (var ticketType in ticketTypes)
                {
                    ticketType.EventId = eventEntity.EventId;
                    await _eventRepository.AddTicketTypeAsync(ticketType);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating event with ticket types for organizer {OrganizerId}", eventEntity.OrganizerId);
                return false;
            }
        }

        public async Task<bool> UpdateEventWithTicketTypesAsync(Event eventEntity, List<TicketType> ticketTypes)
        {
            try
            {
                await _eventRepository.UpdateEventAsync(eventEntity);
                
                // Update ticket types
                foreach (var ticketType in ticketTypes)
                {
                    if (ticketType.TicketTypeId == Guid.Empty)
                    {
                        // New ticket type
                        ticketType.EventId = eventEntity.EventId;
                        await _eventRepository.AddTicketTypeAsync(ticketType);
                    }
                    else
                    {
                        // Update existing ticket type
                        await _eventRepository.UpdateTicketTypeAsync(ticketType);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating event with ticket types for organizer {OrganizerId}", eventEntity.OrganizerId);
                return false;
            }
        }

        public async Task<bool> DeleteEventAsync(Guid eventId, Guid organizerId)
        {
            try
            {
                var eventEntity = await _eventRepository.GetEventByIdAsync(eventId);
                if (eventEntity == null || eventEntity.OrganizerId != organizerId)
                {
                    return false;
                }

                return await _eventRepository.DeleteEventAsync(eventId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting event {EventId} for organizer {OrganizerId}", eventId, organizerId);
                return false;
            }
        }

        public async Task<User?> GetOrganizerProfileAsync(Guid organizerId)
        {
            return await _userRepository.GetUserByIdAsync(organizerId);
        }

        public async Task<bool> UpdateOrganizerProfileAsync(User organizer)
        {
            try
            {
                await _userRepository.UpdateUserAsync(organizer);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating organizer profile {OrganizerId}", organizer.UserId);
                return false;
            }
        }

        public async Task<OrganizerReportViewModel> GenerateSalesReportAsync(Guid organizerId, DateTime startDate, DateTime endDate)
        {
            try
            {
                var events = await _eventRepository.GetOrganizerEventsAsync(organizerId);
                var bookings = await _bookingRepository.GetBookingsByOrganizerAndDateRangeAsync(organizerId, startDate, endDate);

                var report = new OrganizerReportViewModel
                {
                    StartDate = startDate,
                    EndDate = endDate
                };

                foreach (var eventEntity in events.Where(e => e.Date >= startDate && e.Date <= endDate))
                {
                    var eventBookings = bookings.Where(b => b.EventId == eventEntity.EventId && b.Status == BookingStatus.Confirmed);
                    
                    var eventSales = new EventSalesReport
                    {
                        EventId = eventEntity.EventId,
                        EventTitle = eventEntity.Title,
                        EventDate = eventEntity.Date,
                        VenueName = eventEntity.Venue.Name,
                        BookingsCount = eventBookings.Count(),
                        TicketsSold = eventBookings.Sum(b => b.Quantity),
                        Revenue = eventBookings.Sum(b => b.TotalAmount)
                    };

                    // Add ticket type sales
                    foreach (var ticketType in eventEntity.TicketTypes)
                    {
                        var ticketTypeBookings = eventBookings.Where(b => b.TicketTypeId == ticketType.TicketTypeId);
                        eventSales.TicketTypeSales.Add(new TicketTypeSales
                        {
                            TicketTypeName = ticketType.Name,
                            Price = ticketType.Price,
                            SoldQuantity = ticketTypeBookings.Sum(b => b.Quantity),
                            Revenue = ticketTypeBookings.Sum(b => b.TotalAmount)
                        });
                    }

                    report.EventSales.Add(eventSales);
                }

                report.TotalRevenue = report.EventSales.Sum(e => e.Revenue);
                report.TotalTicketsSold = report.EventSales.Sum(e => e.TicketsSold);
                report.TotalBookings = report.EventSales.Sum(e => e.BookingsCount);

                return report;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating sales report for organizer {OrganizerId}", organizerId);
                throw;
            }
        }

        public async Task<OrganizerReportViewModel> GenerateRevenueReportAsync(Guid organizerId, DateTime startDate, DateTime endDate)
        {
            // For now, revenue report is the same as sales report
            // In the future, this could include additional revenue calculations
            return await GenerateSalesReportAsync(organizerId, startDate, endDate);
        }
    }
}
