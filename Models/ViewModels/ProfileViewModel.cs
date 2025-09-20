using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace EventTicketingWebApp.Models
{
    [Authorize] // ensures only logged-in users can access
    public class ProfileViewModel
    {
        // Basic User Details
        public string Id { get; set; }             // UserId from the database
        
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }      // Customer's first name
        
        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }       // Customer's last name
        
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }          // Customer's email
        
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        [RegularExpression(@"^[0-9+\-\s\(\)]+$", ErrorMessage = "Please enter a valid phone number")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }    // Contact number

        // Optional Address (if available)
        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
        [Display(Name = "Address")]
        public string Address { get; set; }

        // Loyalty points (display as string to handle null easily)
        public string LoyaltyPoints { get; set; }

        // Member since date
        public DateTime CreatedAt { get; set; }

        // User's bookings and events - using simple DTOs instead of EF entities
        public IEnumerable<BookingSummary> UpcomingBookings { get; set; } = new List<BookingSummary>();
        public IEnumerable<BookingSummary> PastBookings { get; set; } = new List<BookingSummary>();

        // Loyalty points history - using simple DTOs instead of EF entities
        public IEnumerable<LoyaltyTransactionSummary> LoyaltyPointsHistory { get; set; } = new List<LoyaltyTransactionSummary>();

        // Computed property - full name (handles null values safely)
        public string FullName => $"{FirstName ?? ""} {LastName ?? ""}".Trim();

        // Computed property - member since year
        public string MemberSinceYear => CreatedAt.Year.ToString();
    }

    // Simple DTOs to avoid EF relationship issues
    public class BookingSummary
    {
        public Guid BookingId { get; set; }
        public string EventTitle { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public string VenueName { get; set; } = string.Empty;
        public string TicketTypeName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal TotalAmount { get; set; }
        public string EventBanner { get; set; } = string.Empty;
    }

    public class LoyaltyTransactionSummary
    {
        public int Points { get; set; }
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string TransactionType { get; set; } = string.Empty;
    }
}
