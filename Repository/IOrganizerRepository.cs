using System;
using System.Collections.Generic;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Models;

namespace EventTicketingWebApp.Repository
{
    public interface IOrganizerRepository
    {
        // Event management
        Event GetEventById(Guid eventId);
        List<Event> GetEventsByOrganizer(Guid organizerId);
        bool CreateEvent(Event eventObj);
        bool UpdateEvent(Event eventObj);
        bool DeleteEvent(Guid eventId);
        bool EventExists(Guid eventId);

        // User/Organizer management
        User GetUserById(Guid userId);
        bool UpdateUser(User user);

        // Categories and Venues for dropdowns
        List<EventCategory> GetAllCategories();
        List<EventVenue> GetAllVenues();

        // Report data
        SalesReportData GetSalesReport(Guid organizerId, DateTime startDate, DateTime endDate, Guid? eventId);
        List<AttendeeReportData> GetAttendeeReport(Guid organizerId, DateTime startDate, DateTime endDate, Guid? eventId);

        // Dashboard data
        OrganizerDashboardViewModel GetDashboardData(Guid organizerId);
        List<MonthlyRevenue> GetMonthlyRevenue(Guid organizerId, int months = 12);

        // Report generation
        bool CreateReport(Report report);
        List<Report> GetReportsByOrganizer(Guid organizerId);
    }
}