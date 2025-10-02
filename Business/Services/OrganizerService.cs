using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Models.ViewModels;
using EventTicketingWebApp.Repository.Interface;
using Microsoft.Extensions.Logging;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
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
                    ActiveEvents = events.Count(e => e.Status == EventStatus.Published && e.Date > DateTime.Now),
                    DraftEvents = events.Count(e => e.Status == EventStatus.Draft),
                    CompletedEvents = events.Count(e => e.Status == EventStatus.Completed),
                    TotalBookings = bookings.Count,
                    RecentEvents = events.OrderByDescending(e => e.CreatedAt).Take(5).ToList(),
                    UpcomingEvents = events.Where(e => e.Date > DateTime.Now && e.Status == EventStatus.Published)
                                          .OrderBy(e => e.Date).Take(5).ToList(),
                    PastEvents = events.Where(e => e.Date <= DateTime.Now)
                                      .OrderByDescending(e => e.Date).Take(5).ToList()
                };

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

                var existingTicketTypes = await _eventRepository.GetTicketTypesByEventIdAsync(eventEntity.EventId);

                var updatedTicketTypeIds = ticketTypes
                    .Where(tt => tt.TicketTypeId != Guid.Empty)
                    .Select(tt => tt.TicketTypeId)
                    .ToList();

                var ticketTypesToDelete = existingTicketTypes
                    .Where(et => !updatedTicketTypeIds.Contains(et.TicketTypeId))
                    .ToList();

                foreach (var ticketTypeToDelete in ticketTypesToDelete)
                {
                    var hasBookings = await _eventRepository.HasTicketTypeBookingsAsync(ticketTypeToDelete.TicketTypeId);
                    if (!hasBookings)
                    {
                        await _eventRepository.DeleteTicketTypeAsync(ticketTypeToDelete.TicketTypeId);
                    }
                }

                foreach (var ticketType in ticketTypes)
                {
                    if (ticketType.TicketTypeId == Guid.Empty)
                    {
                        ticketType.TicketTypeId = Guid.NewGuid();
                        ticketType.EventId = eventEntity.EventId;
                        ticketType.CreatedAt = DateTime.UtcNow;
                        ticketType.ModifiedAt = DateTime.UtcNow;
                        await _eventRepository.AddTicketTypeAsync(ticketType);
                    }
                    else
                    {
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
            var events = await _eventRepository.GetOrganizerEventsAsync(organizerId);
            var bookings = await _bookingRepository.GetBookingsByOrganizerAndDateRangeAsync(organizerId, startDate, endDate);

            var report = new OrganizerReportViewModel
            {
                StartDate = startDate,
                EndDate = endDate
            };

            foreach (var eventEntity in events)
            {
                var eventBookings = bookings.Where(b => b.EventId == eventEntity.EventId && b.Status == BookingStatus.Confirmed);

                if (!eventBookings.Any()) continue;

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

        public async Task<OrganizerReportViewModel> GenerateRevenueReportAsync(Guid organizerId, DateTime startDate, DateTime endDate)
        {
            return await GenerateSalesReportAsync(organizerId, startDate, endDate);
        }

        // Sales Report PDF
        public byte[] GenerateSalesReportPdf(OrganizerReportViewModel report)
        {
            using (var ms = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4, 40, 40, 40, 40);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

                doc.Add(new Paragraph("Sales Report", titleFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph($"Period: {report.StartDate:yyyy-MM-dd} to {report.EndDate:yyyy-MM-dd}", normalFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("\n"));

                doc.Add(new Paragraph($"Total Bookings: {report.TotalBookings}", normalFont));
                doc.Add(new Paragraph($"Total Tickets Sold: {report.TotalTicketsSold}", normalFont));
                doc.Add(new Paragraph($"Total Revenue: ${report.TotalRevenue}", normalFont));
                doc.Add(new Paragraph("\n"));

                foreach (var ev in report.EventSales)
                {
                    doc.Add(new Paragraph($"{ev.EventTitle} ({ev.EventDate:yyyy-MM-dd})", headerFont));
                    doc.Add(new Paragraph($"Venue: {ev.VenueName}", normalFont));
                    doc.Add(new Paragraph($"Bookings: {ev.BookingsCount}, Tickets: {ev.TicketsSold}, Revenue: ${ev.Revenue}", normalFont));
                    doc.Add(new Paragraph("\n"));

                    PdfPTable table = new PdfPTable(4) { WidthPercentage = 100 };
                    table.AddCell(new Phrase("Ticket Type", headerFont));
                    table.AddCell(new Phrase("Price", headerFont));
                    table.AddCell(new Phrase("Sold", headerFont));
                    table.AddCell(new Phrase("Revenue", headerFont));

                    foreach (var tt in ev.TicketTypeSales)
                    {
                        table.AddCell(new Phrase(tt.TicketTypeName, normalFont));
                        table.AddCell(new Phrase($"${tt.Price}", normalFont));
                        table.AddCell(new Phrase(tt.SoldQuantity.ToString(), normalFont));
                        table.AddCell(new Phrase($"${tt.Revenue}", normalFont));
                    }

                    doc.Add(table);
                    doc.Add(new Paragraph("\n"));
                }

                doc.Add(new Paragraph($"Generated on {DateTime.Now:yyyy-MM-dd HH:mm}", normalFont) { Alignment = Element.ALIGN_RIGHT });
                doc.Close();
                return ms.ToArray();
            }
        }

        // Revenue Report PDF
        public byte[] GenerateRevenueReportPdf(OrganizerReportViewModel report)
        {
            using (var ms = new MemoryStream())
            {
                Document doc = new Document(PageSize.A4, 40, 40, 40, 40);
                PdfWriter.GetInstance(doc, ms);
                doc.Open();

                var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
                var headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
                var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

                doc.Add(new Paragraph("Revenue Report", titleFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph($"Period: {report.StartDate:yyyy-MM-dd} to {report.EndDate:yyyy-MM-dd}", normalFont) { Alignment = Element.ALIGN_CENTER });
                doc.Add(new Paragraph("\n"));

                doc.Add(new Paragraph($"Total Revenue: ${report.TotalRevenue}", headerFont));
                doc.Add(new Paragraph("\n"));

                PdfPTable table = new PdfPTable(4) { WidthPercentage = 100 };
                table.AddCell(new Phrase("Event", headerFont));
                table.AddCell(new Phrase("Date", headerFont));
                table.AddCell(new Phrase("Tickets Sold", headerFont));
                table.AddCell(new Phrase("Revenue", headerFont));

                foreach (var ev in report.EventSales)
                {
                    table.AddCell(new Phrase(ev.EventTitle, normalFont));
                    table.AddCell(new Phrase(ev.EventDate.ToString("yyyy-MM-dd"), normalFont));
                    table.AddCell(new Phrase(ev.TicketsSold.ToString(), normalFont));
                    table.AddCell(new Phrase($"${ev.Revenue}", normalFont));
                }

                doc.Add(table);
                doc.Add(new Paragraph("\n"));
                doc.Add(new Paragraph($"Generated on {DateTime.Now:yyyy-MM-dd HH:mm}", normalFont) { Alignment = Element.ALIGN_RIGHT });

                doc.Close();
                return ms.ToArray();
            }
        }
    }
}
