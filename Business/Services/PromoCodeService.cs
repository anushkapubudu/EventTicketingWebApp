using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EventTicketingWebApp.Business.Services
{
    public class PromoCodeService : IPromoCodeService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<PromoCodeService> _logger;

        public PromoCodeService(ApplicationDbContext context, ILogger<PromoCodeService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<IEnumerable<PromotionalDiscount>> GetAllPromoCodesAsync()
        {
            try
            {
                return await _context.PromotionalDiscounts
                                     .Where(p => p.DeletedAt == null)
                                     .OrderBy(p => p.PromoCode)
                                     .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting all promo codes: {ex.Message}");
                throw;
            }
        }

        public async Task<PromotionalDiscount?> GetPromoCodeByIdAsync(Guid id)
        {
            try
            {
                return await _context.PromotionalDiscounts
                                     .Where(p => p.DeletedAt == null)
                                     .FirstOrDefaultAsync(p => p.DiscountId == id);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error getting promo code by ID {id}: {ex.Message}");
                throw;
            }
        }

        public async Task CreatePromoCodeAsync(PromotionalDiscount promoCode)
        {
            try
            {
                // Validate business rules
                await ValidatePromoCodeAsync(promoCode);

                // Check for duplicate promo code
                var existingPromoCode = await _context.PromotionalDiscounts
                    .FirstOrDefaultAsync(p => p.PromoCode.ToLower() == promoCode.PromoCode.ToLower() && p.DeletedAt == null);
                
                if (existingPromoCode != null)
                {
                    throw new InvalidOperationException($"A promo code with the name '{promoCode.PromoCode}' already exists.");
                }

                promoCode.DiscountId = Guid.NewGuid();
                promoCode.CreatedAt = DateTime.Now;
                _context.PromotionalDiscounts.Add(promoCode);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Promo code created successfully with ID: {promoCode.DiscountId}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating promo code: {ex.Message}");
                throw;
            }
        }

        public async Task UpdatePromoCodeAsync(PromotionalDiscount promoCode)
        {
            try
            {
                var existingPromoCode = await _context.PromotionalDiscounts.FirstOrDefaultAsync(p => p.DiscountId == promoCode.DiscountId && p.DeletedAt == null);
                if (existingPromoCode == null)
                {
                    throw new KeyNotFoundException($"Promo code with ID {promoCode.DiscountId} not found.");
                }

                // Validate business rules
                await ValidatePromoCodeAsync(promoCode);

                // Check for duplicate promo code (excluding current record)
                var duplicatePromoCode = await _context.PromotionalDiscounts
                    .FirstOrDefaultAsync(p => p.PromoCode.ToLower() == promoCode.PromoCode.ToLower() 
                                           && p.DiscountId != promoCode.DiscountId 
                                           && p.DeletedAt == null);
                
                if (duplicatePromoCode != null)
                {
                    throw new InvalidOperationException($"A promo code with the name '{promoCode.PromoCode}' already exists.");
                }

                existingPromoCode.PromoCode = promoCode.PromoCode;
                existingPromoCode.Description = promoCode.Description;
                existingPromoCode.Value = promoCode.Value;
                existingPromoCode.ValidFrom = promoCode.ValidFrom;
                existingPromoCode.ValidTo = promoCode.ValidTo;
                existingPromoCode.TotalUsageLimit = promoCode.TotalUsageLimit;
                existingPromoCode.PerUserLimit = promoCode.PerUserLimit;
                existingPromoCode.ModifiedAt = DateTime.Now;

                _context.PromotionalDiscounts.Update(existingPromoCode);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Promo code updated successfully with ID: {promoCode.DiscountId}");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating promo code with ID {promoCode.DiscountId}: {ex.Message}");
                throw;
            }
        }

        public async Task<bool> DeletePromoCodeAsync(Guid id)
        {
            try
            {
                var promoCode = await _context.PromotionalDiscounts.FirstOrDefaultAsync(p => p.DiscountId == id && p.DeletedAt == null);
                if (promoCode == null)
                {
                    return false;
                }

                promoCode.DeletedAt = DateTime.Now;
                promoCode.ModifiedAt = DateTime.Now;
                _context.PromotionalDiscounts.Update(promoCode);
                await _context.SaveChangesAsync();
                _logger.LogInformation($"Promo code deleted successfully with ID: {id}");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting promo code with ID {id}: {ex.Message}");
                throw;
            }
        }

        private async Task ValidatePromoCodeAsync(PromotionalDiscount promoCode)
        {
            // Only validate business rules that can't be handled by model validation
            // Basic field validation is handled by model attributes
            
            // Validate that Valid From is not in the past (allow some flexibility for testing)
            if (promoCode.ValidFrom < DateTime.Now.AddMinutes(-5))
            {
                throw new ArgumentException("Valid From date cannot be in the past.");
            }
        }
    }
}
