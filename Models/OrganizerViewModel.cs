using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace EventTicketingWebApp.Models
{
    // Main ViewModels

    public class EventsViewModel
    {
        public Guid EventId { get; set; }

        [Required(ErrorMessage = "Event title is required")]
        [Display(Name = "Event Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event description is required")]
        [Display(Name = "Description")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Event date is required")]
        [Display(Name = "Event Date")]
        [DataType(DataType.DateTime)]
        public DateTime Date { get; set; }

        [Required(ErrorMessage = "Please select a category")]
        [Display(Name = "Category")]
        public Guid CategoryId { get; set; }

        [Display(Name = "Category Name")]
        public string CategoryName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please select a venue")]
        [Display(Name = "Venue")]
        public Guid VenueId { get; set; }

        [Display(Name = "Venue Name")]
        public string VenueName { get; set; } = string.Empty;

        [Display(Name = "Venue Address")]
        public string VenueAddress { get; set; } = string.Empty;

        [Display(Name = "Event Image URL")]
        public string ImageUrl { get; set; } = string.Empty;

        [Display(Name = "Expected Capacity")]
        [Range(1, int.MaxValue, ErrorMessage = "Capacity must be at least 1")]
        public int ExpectedCapacity { get; set; }

        [Display(Name = "Status")]
        public string Status { get; set; } = "Draft";

        public Guid OrganizerId { get; set; }

        // Navigation properties for dropdowns
        public List<CategoryDropdownItem> Categories { get; set; } = new List<CategoryDropdownItem>();
        public List<VenueDropdownItem> Venues { get; set; } = new List<VenueDropdownItem>();
    }

    // Organizer Profile ViewModel
    public class OrganizerProfileViewModel
    {
        public Guid UserId { get; set; }

        [Required(ErrorMessage = "First name is required")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Last name is required")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email address")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid phone number")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Organization Name")]
        public string OrganizationName { get; set; } = string.Empty;

        [Display(Name = "Organization Description")]
        public string OrganizationDescription { get; set; } = string.Empty;

        [Display(Name = "Organization Address")]
        public string OrganizationAddress { get; set; } = string.Empty;

        [Display(Name = "Organization Telephone")]
        public string OrganizationTelephone { get; set; } = string.Empty;

        // Profile statistics
        public int TotalEvents { get; set; }
        public int TotalTicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }
        public DateTime? JoinedDate { get; set; }

        // Permission flags
        public bool CanViewAnalytics { get; set; } = true;
        public bool CanGenerateReports { get; set; } = true;
        public bool CanCreateEvents { get; set; } = true;

        // Computed properties
        public string FullName => $"{FirstName} {LastName}".Trim();
        public string DisplayName => !string.IsNullOrEmpty(OrganizationName) ? OrganizationName : FullName;
    }

    public class OrganizerDashboardViewModel
    {
        public Guid OrganizerId { get; set; }
        public string OrganizerName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Dashboard statistics
        public int TotalEvents { get; set; }
        public int ActiveEvents { get; set; }
        public int TotalTicketsSold { get; set; }
        public decimal TotalRevenue { get; set; }

        // Recent events
        public List<EventSummary> RecentEvents { get; set; } = new List<EventSummary>();

        // Monthly revenue data for charts
        public List<MonthlyRevenue> MonthlyRevenues { get; set; } = new List<MonthlyRevenue>();
    }

    public class ReportViewModel
    {
        public Guid OrganizerId { get; set; }
        public string ReportType { get; set; } = "SalesAndRevenue";

        [Display(Name = "Start Date")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; } = DateTime.Now.AddMonths(-1);

        [Display(Name = "End Date")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; } = DateTime.Now;

        [Display(Name = "Event")]
        public Guid? EventId { get; set; }

        // Report data
        public SalesReportData SalesReport { get; set; } = new SalesReportData();
        public List<AttendeeReportData> AttendeeReport { get; set; } = new List<AttendeeReportData>();

        // Available events for dropdown
        public List<EventDropdownItem> Events { get; set; } = new List<EventDropdownItem>();
    }

    // Supporting Classes

    public class CategoryDropdownItem
    {
        public Guid CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }

    public class VenueDropdownItem
    {
        public Guid VenueId { get; set; }
        public string VenueName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
    }

    public class EventSummary
    {
        public Guid EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public int TicketsSold { get; set; }
        public decimal Revenue { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string VenueName { get; set; } = string.Empty;
    }

    public class MonthlyRevenue
    {
        public string Month { get; set; } = string.Empty;
        public decimal Revenue { get; set; }
        public int TicketsSold { get; set; }
    }

    public class EventDropdownItem
    {
        public Guid EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
    }

    public class SalesReportData
    {
        public decimal TotalRevenue { get; set; }
        public int TotalTicketsSold { get; set; }
        public int TotalEvents { get; set; }
        public List<EventSalesData> EventSales { get; set; } = new List<EventSalesData>();
        public List<TicketTypeSalesData> TicketTypeSales { get; set; } = new List<TicketTypeSalesData>();
    }

    public class EventSalesData
    {
        public Guid EventId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public decimal Revenue { get; set; }
        public int TicketsSold { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string VenueName { get; set; } = string.Empty;
    }

    public class TicketTypeSalesData
    {
        public string TicketTypeName { get; set; } = string.Empty;
        public string EventTitle { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int QuantitySold { get; set; }
        public decimal Revenue { get; set; }
    }

    public class AttendeeReportData
    {
        public Guid BookingId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string EventTitle { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public DateTime BookingDate { get; set; }
        public string TicketType { get; set; } = string.Empty;
        public int TicketQuantity { get; set; }
        public decimal AmountPaid { get; set; }
    }
}