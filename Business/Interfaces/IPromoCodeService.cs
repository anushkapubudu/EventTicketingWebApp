using EventTicketingWebApp.Data.Entities;

namespace EventTicketingWebApp.Business.Interfaces
{
    public interface IPromoCodeService
    {
        Task<IEnumerable<PromotionalDiscount>> GetAllPromoCodesAsync();
        Task<PromotionalDiscount?> GetPromoCodeByIdAsync(Guid id);
        Task CreatePromoCodeAsync(PromotionalDiscount promoCode);
        Task UpdatePromoCodeAsync(PromotionalDiscount promoCode);
        Task<bool> DeletePromoCodeAsync(Guid id);
    }
}
