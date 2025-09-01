using EventTicketingWebApp.Helper;
using EventTicketingWebApp.Domain.Enums;

namespace EventTicketingWebApp.Domain.Entities
{
    public class Report : CommonProps
    {
        public Guid ReportId { get; set; }
        public Guid GeneratedBy { get; set; }
        public ReportType ReportType { get; set; }
        public DateTime GenerationDate { get; set; }
        public string? FilePath { get; set; }

        // Navigation properties
        public virtual User GeneratedByUser { get; set; } = null!;
    }
}
