using System;
using System.Collections.Generic;
using System.Linq;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Services.Interfaces;
using EventTicketingWebApp.Repository;
using EventTicketingWebApp.Helpers;

namespace EventTicketingWebApp.Services
{
    public class OrganizerService : IOrganizerService
    {
        private readonly IOrganizerRepository _repository;

        public OrganizerService(IOrganizerRepository repository)
        {
            _repository = repository;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        // Event services
        public EventsViewModel GetEventViewModel(Guid eventId)
        {
            var eventObj = _repository.GetEventById(eventId);
            if (eventObj == null) return null;

            return new EventsViewModel
            {
                EventId = eventObj.EventId,
                Title = eventObj.Title,
                Description = eventObj.Description,
                Date = eventObj.Date, // Fixed: Date property
                CategoryId = eventObj.CategoryId,
                VenueId = eventObj.VenueId,
                ImageUrl = eventObj.EventBanner, // Fixed: EventBanner property
                Status = eventObj.Status.ToString(), // Convert enum to string
                OrganizerId = eventObj.OrganizerId,
                Categories = GetCategoryDropdownItems(),
                Venues = GetVenueDropdownItems()
            };
        }

        public EventsViewModel GetNewEventViewModel(Guid organizerId)
        {
            return new EventsViewModel
            {
                EventId = Guid.NewGuid(),
                OrganizerId = organizerId,
                Date = DateTime.Now.AddDays(7),
                Status = EventStatus.Draft.ToString(), // Convert enum to string
                Categories = GetCategoryDropdownItems(),
                Venues = GetVenueDropdownItems()
            };
        }

        public List<EventSummary> GetOrganizerEvents(Guid organizerId)
        {
            var events = _repository.GetEventsByOrganizer(organizerId);
            return events.Select(e => new EventSummary
            {
                EventId = e.EventId,
                Title = e.Title,
                EventDate = e.Date, // Fixed: Date property
                Status = e.Status.ToString(), // Convert enum to string
                CategoryName = e.Category?.Name ?? "",
                VenueName = e.Venue?.Name ?? ""
            }).ToList();
        }

        public bool CreateEvent(EventsViewModel model)
        {
            // Parse status string back to enum
            EventStatus status = EventStatus.Draft; // Default
            if (Enum.TryParse<EventStatus>(model.Status, out EventStatus parsedStatus))
            {
                status = parsedStatus;
            }

            var eventObj = new Event
            {
                EventId = model.EventId,
                Title = model.Title,
                Description = model.Description,
                Date = model.Date, // Fixed: Date property
                CategoryId = model.CategoryId,
                VenueId = model.VenueId,
                EventBanner = model.ImageUrl, // Fixed: EventBanner property
                Status = status, // Use enum value
                OrganizerId = model.OrganizerId
            };

            return _repository.CreateEvent(eventObj);
        }

        public bool UpdateEvent(EventsViewModel model)
        {
            var eventObj = _repository.GetEventById(model.EventId);
            if (eventObj == null) return false;

            // Parse status string back to enum
            EventStatus status = eventObj.Status; // Keep existing if parsing fails
            if (Enum.TryParse<EventStatus>(model.Status, out EventStatus parsedStatus))
            {
                status = parsedStatus;
            }

            eventObj.Title = model.Title;
            eventObj.Description = model.Description;
            eventObj.Date = model.Date; // Fixed: Date property
            eventObj.CategoryId = model.CategoryId;
            eventObj.VenueId = model.VenueId;
            eventObj.EventBanner = model.ImageUrl; // Fixed: EventBanner property
            eventObj.Status = status; // Use enum value

            return _repository.UpdateEvent(eventObj);
        }

        public bool DeleteEvent(Guid eventId)
        {
            return _repository.DeleteEvent(eventId);
        }

        // Dashboard services
        public OrganizerDashboardViewModel GetDashboardData(Guid organizerId)
        {
            return _repository.GetDashboardData(organizerId);
        }

        // Profile services
        public User GetOrganizerProfile(Guid organizerId)
        {
            return _repository.GetUserById(organizerId);
        }

        public bool UpdateOrganizerProfile(User user)
        {
            return _repository.UpdateUser(user);
        }

        // Report services
        public ReportViewModel GetReportViewModel(Guid organizerId)
        {
            return new ReportViewModel
            {
                OrganizerId = organizerId,
                Events = GetEventDropdownItems(organizerId)
            };
        }

        public SalesReportData GenerateSalesReport(Guid organizerId, DateTime startDate, DateTime endDate, Guid? eventId)
        {
            return _repository.GetSalesReport(organizerId, startDate, endDate, eventId);
        }

        public List<AttendeeReportData> GenerateAttendeeReport(Guid organizerId, DateTime startDate, DateTime endDate, Guid? eventId)
        {
            return _repository.GetAttendeeReport(organizerId, startDate, endDate, eventId);
        }

        public byte[] GeneratePdfReport(string reportType, Guid organizerId, DateTime startDate, DateTime endDate, Guid? eventId)
        {
            var organizer = _repository.GetUserById(organizerId);
            var organizerName = $"{organizer?.FirstName} {organizer?.LastName}";

            if (reportType == "SalesAndRevenue")
            {
                var salesData = GenerateSalesReport(organizerId, startDate, endDate, eventId);
                return GenerateSalesPdfReport(salesData, organizerName, startDate, endDate);
            }
            else if (reportType == "Attendee")
            {
                var attendeeData = GenerateAttendeeReport(organizerId, startDate, endDate, eventId);
                return GenerateAttendeePdfReport(attendeeData, organizerName, startDate, endDate);
            }

            return null;
        }

        // Utility services
        public List<CategoryDropdownItem> GetCategoryDropdownItems()
        {
            var categories = _repository.GetAllCategories();
            return categories.Select(c => new CategoryDropdownItem
            {
                CategoryId = c.CategoryId,
                CategoryName = c.Name
            }).ToList();
        }

        public List<VenueDropdownItem> GetVenueDropdownItems()
        {
            var venues = _repository.GetAllVenues();
            return venues.Select(v => new VenueDropdownItem
            {
                VenueId = v.VenueId,
                VenueName = v.Name,
                Address = v.Address
            }).ToList();
        }

        public List<EventDropdownItem> GetEventDropdownItems(Guid organizerId)
        {
            var events = _repository.GetEventsByOrganizer(organizerId);
            return events.Select(e => new EventDropdownItem
            {
                EventId = e.EventId,
                Title = e.Title,
                EventDate = e.Date // Fixed: Date property
            }).ToList();
        }

        // Private PDF generation methods
        private byte[] GenerateSalesPdfReport(SalesReportData data, string organizerName, DateTime startDate, DateTime endDate)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header()
                        .Text($"Sales and Revenue Report - {organizerName}")
                        .SemiBold().FontSize(16).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Item().Text($"Report Period: {startDate:dd/MM/yyyy} to {endDate:dd/MM/yyyy}");
                            x.Item().PaddingTop(20).Text($"Generated on: {DateTime.Now:dd/MM/yyyy HH:mm}");

                            // Summary section
                            x.Item().PaddingTop(20).Text("Summary").SemiBold().FontSize(14);
                            x.Item().PaddingTop(10).Row(row =>
                            {
                                row.RelativeItem().Text($"Total Events: {data.TotalEvents}");
                                row.RelativeItem().Text($"Total Tickets Sold: {data.TotalTicketsSold}");
                                row.RelativeItem().Text($"Total Revenue: ${data.TotalRevenue:F2}");
                            });

                            // Event Sales table
                            if (data.EventSales.Any())
                            {
                                x.Item().PaddingTop(20).Text("Event Sales Details").SemiBold().FontSize(12);
                                x.Item().PaddingTop(10).Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.ConstantColumn(150);
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(1);
                                        columns.RelativeColumn(1);
                                        columns.RelativeColumn(1);
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Element(CellStyle).Text("Event Date");
                                        header.Cell().Element(CellStyle).Text("Event Title");
                                        header.Cell().Element(CellStyle).Text("Category");
                                        header.Cell().Element(CellStyle).Text("Tickets Sold");
                                        header.Cell().Element(CellStyle).Text("Revenue");
                                    });

                                    foreach (var eventSale in data.EventSales)
                                    {
                                        table.Cell().Element(CellStyle).Text(eventSale.EventDate.ToString("dd/MM/yyyy"));
                                        table.Cell().Element(CellStyle).Text(eventSale.EventTitle);
                                        table.Cell().Element(CellStyle).Text(eventSale.CategoryName);
                                        table.Cell().Element(CellStyle).Text(eventSale.TicketsSold.ToString());
                                        table.Cell().Element(CellStyle).Text($"${eventSale.Revenue:F2}");
                                    }
                                });
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.CurrentPageNumber();
                            x.Span(" / ");
                            x.TotalPages();
                        });
                });
            }).GeneratePdf();

            static IContainer CellStyle(IContainer container)
            {
                return container.DefaultTextStyle(x => x.FontSize(9)).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
            }
        }

        private byte[] GenerateAttendeePdfReport(List<AttendeeReportData> data, string organizerName, DateTime startDate, DateTime endDate)
        {
            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(10));

                    page.Header()
                        .Text($"Attendee Report - {organizerName}")
                        .SemiBold().FontSize(16).FontColor(Colors.Blue.Medium);

                    page.Content()
                        .PaddingVertical(1, Unit.Centimetre)
                        .Column(x =>
                        {
                            x.Item().Text($"Report Period: {startDate:dd/MM/yyyy} to {endDate:dd/MM/yyyy}");
                            x.Item().PaddingTop(20).Text($"Generated on: {DateTime.Now:dd/MM/yyyy HH:mm}");

                            x.Item().PaddingTop(20).Text($"Total Attendees: {data.Count}").SemiBold();

                            if (data.Any())
                            {
                                x.Item().PaddingTop(20).Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(1);
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(1);
                                        columns.RelativeColumn(1);
                                        columns.RelativeColumn(1);
                                    });

                                    table.Header(header =>
                                    {
                                        header.Cell().Element(CellStyle).Text("Attendee Name");
                                        header.Cell().Element(CellStyle).Text("Email");
                                        header.Cell().Element(CellStyle).Text("Event");
                                        header.Cell().Element(CellStyle).Text("Ticket Type");
                                        header.Cell().Element(CellStyle).Text("Booking Date");
                                        header.Cell().Element(CellStyle).Text("Amount");
                                    });

                                    foreach (var attendee in data)
                                    {
                                        table.Cell().Element(CellStyle).Text(attendee.UserName);
                                        table.Cell().Element(CellStyle).Text(attendee.Email);
                                        table.Cell().Element(CellStyle).Text(attendee.EventTitle);
                                        table.Cell().Element(CellStyle).Text(attendee.TicketType);
                                        table.Cell().Element(CellStyle).Text(attendee.BookingDate.ToString("dd/MM/yyyy"));
                                        table.Cell().Element(CellStyle).Text($"${attendee.AmountPaid:F2}");
                                    }
                                });
                            }
                        });

                    page.Footer()
                        .AlignCenter()
                        .Text(x =>
                        {
                            x.CurrentPageNumber();
                            x.Span(" / ");
                            x.TotalPages();
                        });
                });
            }).GeneratePdf();

            static IContainer CellStyle(IContainer container)
            {
                return container.DefaultTextStyle(x => x.FontSize(9)).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
            }
        }
    }
}