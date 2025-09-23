namespace EventTicketingWebApp.Models.SeedData
{
    public class PromotionalDiscountSeedData
    {
        public string PromoCode { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Value { get; set; }
        public int ValidFromOffset { get; set; }
        public int ValidToOffset { get; set; }
        public int TotalUsageLimit { get; set; }
        public int PerUserLimit { get; set; }
    }
}
