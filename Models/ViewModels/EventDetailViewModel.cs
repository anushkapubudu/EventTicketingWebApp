using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Models
{
    public class EventDetailViewModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime Date { get; set; }
        public string Time { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Venue { get; set; } = string.Empty;
        public List<TicketType> TicketTypes { get; set; } = new List<TicketType>();
        public string OrganizerName { get; set; } = string.Empty;
        public string OrganizerDescription { get; set; } = string.Empty;
        public string OrganizerEmail { get; set; } = string.Empty;
        public string OrganizerPhone { get; set; } = string.Empty;
        public string OrganizerWebsite { get; set; } = string.Empty;

        // Keep these for backward compatibility if needed
        public decimal NormalPrice { get; set; }
        public decimal VipPrice { get; set; }
    }
}
