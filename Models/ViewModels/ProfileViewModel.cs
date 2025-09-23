using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;

namespace EventTicketingWebApp.Models
{
    [Authorize]
    public class ProfileViewModel
    {
        public string Id { get; set; }
        
        [Required(ErrorMessage = "First name is required")]
        [StringLength(50, ErrorMessage = "First name cannot exceed 50 characters")]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }
        
        [Required(ErrorMessage = "Last name is required")]
        [StringLength(50, ErrorMessage = "Last name cannot exceed 50 characters")]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }
        
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        [Display(Name = "Email Address")]
        public string Email { get; set; }
        
        [StringLength(20, ErrorMessage = "Phone number cannot exceed 20 characters")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        [StringLength(500, ErrorMessage = "Address cannot exceed 500 characters")]
        [Display(Name = "Address")]
        public string Address { get; set; }

        public string LoyaltyPoints { get; set; }

        public DateTime CreatedAt { get; set; }

        public IEnumerable<BookingSummary> UpcomingBookings { get; set; } = new List<BookingSummary>();
        public IEnumerable<BookingSummary> PastBookings { get; set; } = new List<BookingSummary>();

        public IEnumerable<LoyaltyTransactionSummary> LoyaltyPointsHistory { get; set; } = new List<LoyaltyTransactionSummary>();

        public string FullName => $"{FirstName ?? ""} {LastName ?? ""}".Trim();

        public string MemberSinceYear => CreatedAt.Year.ToString();
    }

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
