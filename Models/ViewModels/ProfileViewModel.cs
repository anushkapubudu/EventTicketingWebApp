using Microsoft.AspNetCore.Authorization;

namespace EventTicketingWebApp.Models
{
    [Authorize] // ensures only logged-in users can access
    public class ProfileViewModel
    {
        // Basic User Details
      
        public string Id { get; set; }             // UserId from the database
        public string FirstName { get; set; }      // Customer's first name
        public string LastName { get; set; }       // Customer's last name
        public string Email { get; set; }          // Customer's email
        public string PhoneNumber { get; set; }    // Contact number

        // Optional Address (if available)
        public string Address { get; set; }

        // Loyalty points (display as string to handle null easily)
        public string LoyaltyPoints { get; set; }

        // Computed property - full name (handles null values safely)
        public string FullName => $"{FirstName ?? ""} {LastName ?? ""}".Trim();
    }
}
