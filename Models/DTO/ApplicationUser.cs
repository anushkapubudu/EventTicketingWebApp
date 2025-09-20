namespace EventTicketingWebApp.Models
{
    public class ApplicationUser
    {
        // Custom fields for your project
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PostalCode { get; set; }
        public int LoyaltyPoints { get; set; }
        public string PhoneNumber { get; internal set; }
        public string Email { get; internal set; }
        public string Id { get; internal set; }
    }
}
