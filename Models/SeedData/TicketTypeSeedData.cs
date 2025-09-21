namespace EventTicketingWebApp.Models.SeedData
{
    public class TicketTypeSeedData
    {
        public string EventTitle { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int AvailableQuantity { get; set; }
        public int TotalQuantity { get; set; }
        public int SaleStartDateOffset { get; set; }
        public int SaleEndDateOffset { get; set; }
    }
}
