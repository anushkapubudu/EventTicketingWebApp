using EventTicketingWebApp.Helpers;
using System.Data;
using System.Security.Claims;

namespace EventTicketingWebApp.Data.Entities
{
    public class Customer
    {
        // You already inherit:
        // UserId, Username, Email, PasswordHash, FirstName, LastName,
        // PhoneNumber, Role, LoyaltyPointsBalance, IsActive, etc.

        // Add any customer-specific fields here (optional):
        public DateTime? DateOfBirth { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? Country { get; set; }

        // Navigation properties
        public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
        public virtual ICollection<Booking> CustomerBookings { get; set; } = new List<Booking>();
        public UserRole Role { get; private set; }

        public Customer()
        {
            // Ensure Role is always "Customer"
            Role = UserRole.Customer;
        }

        internal static async Task GetUserAsync(ClaimsPrincipal user)
        {
            throw new NotImplementedException();
        }
    }
}
