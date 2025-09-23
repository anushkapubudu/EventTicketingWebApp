namespace EventTicketingWebApp.Models
{
    public class UserReportViewModel
    {
        public List<UserDetails> Users { get; set; } = new List<UserDetails>();
        public int TotalUsers { get; set; }
        public int TotalOrganizers { get; set; }
        public int TotalCustomers { get; set; }
    }

    public class UserDetails
    {
        public Guid Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTime RegistrationDate { get; set; }
        public int TicketsPurchased { get; set; }
    }
}