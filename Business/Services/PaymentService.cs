using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Models;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace EventTicketingWebApp.Business.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentService> _logger;
        private readonly PayHereHelper _payHereHelper;

        public PaymentService(ApplicationDbContext context, IConfiguration configuration, ILogger<PaymentService> logger, PayHereHelper payHereHelper)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
            _payHereHelper = payHereHelper;
        }

        public async Task<PaymentInitiationResult> InitiatePaymentAsync(PaymentRequestModel request)
        {
            try
            {
                // Create booking record
                var booking = new Booking
                {
                    BookingId = Guid.NewGuid(),
                    UserId = request.UserId,
                    EventId = request.EventId,
                    TicketTypeId = request.TicketTypeId,
                    Quantity = request.Quantity,
                    BookingDate = DateTime.UtcNow,
                    Subtotal = request.Subtotal,
                    DiscountAmount = request.DiscountAmount,
                    LoyaltyPointsUsed = request.LoyaltyPointsUsed,
                    LoyaltyPointsDiscount = (int)(request.LoyaltyPointsUsed * 0.5m), // 2 points = 1 LKR (1 point = 0.50 LKR)
                    TotalAmount = request.TotalAmount,
                    PaymentStatus = PaymentStatus.Pending,
                    Status = BookingStatus.Pending,
                    DiscountId = request.DiscountId
                };

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                // Generate PayHere form data using helper
                var formData = _payHereHelper.CreatePaymentFormData(request, booking.BookingId);

                return new PaymentInitiationResult
                {
                    Success = true,
                    BookingId = booking.BookingId,
                    PaymentUrl = formData.PaymentUrl,
                    Message = "Payment initiated successfully",
                    
                    // PayHere form data
                    MerchantId = formData.MerchantId,
                    ReturnUrl = formData.ReturnUrl,
                    CancelUrl = formData.CancelUrl,
                    NotifyUrl = formData.NotifyUrl,
                    FirstName = formData.FirstName,
                    LastName = formData.LastName,
                    Email = formData.Email,
                    Phone = formData.Phone,
                    Address = formData.Address,
                    City = formData.City,
                    Country = formData.Country,
                    OrderId = formData.OrderId,
                    Items = formData.Items,
                    Currency = formData.Currency,
                    Amount = formData.Amount,
                    Hash = formData.Hash
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initiating payment for user {UserId}", request.UserId);
                return new PaymentInitiationResult
                {
                    Success = false,
                    Message = "Failed to initiate payment"
                };
            }
        }

        public async Task<PaymentCallbackResult> ProcessCallbackAsync(PaymentCallbackModel callback)
        {
            try
            {
                _logger.LogInformation("Processing payment callback for OrderId: {OrderId}", callback.OrderId);
                
                // Verify the callback signature using PayHere helper
                var signatureValid = _payHereHelper.ValidateCallbackSignature(callback);
                
                if (!signatureValid)
                {
                    _logger.LogWarning("Invalid signature for OrderId: {OrderId}", callback.OrderId);
                    return new PaymentCallbackResult
                    {
                        Success = false,
                        Message = "Invalid signature"
                    };
                }

                var booking = await _context.Bookings
                    .Include(b => b.User)
                    .Include(b => b.Tickets)
                    .Include(b => b.TicketType)
                    .FirstOrDefaultAsync(b => b.BookingId.ToString() == callback.OrderId);

                if (booking == null)
                {
                    _logger.LogError("Booking not found for OrderId: {OrderId}", callback.OrderId);
                    return new PaymentCallbackResult
                    {
                        Success = false,
                        Message = "Booking not found"
                    };
                }

                // Update booking status based on payment result
                if (callback.Status == "2") // Success
                {
                    booking.PaymentStatus = PaymentStatus.Completed;
                    booking.Status = BookingStatus.Confirmed;

                    // Create transaction record
                    var transaction = new Transaction
                    {
                        TransactionId = Guid.NewGuid(),
                        BookingId = booking.BookingId,
                        Amount = booking.TotalAmount,
                        TransactionDate = DateTime.UtcNow,
                        GatewayTransactionId = callback.PaymentId,
                        PaymentMethod = PaymentMethod.CreditCard, 
                        Status = TransactionStatus.Completed,
                        ResponseCode = callback.Status
                    };

                    _context.Transactions.Add(transaction);

                    // Deduct used loyalty points from user's balance
                    if (booking.LoyaltyPointsUsed > 0)
                    {
                        var loyaltyDeductionTransaction = new LoyaltyPointsTransaction
                        {
                            TransactionId = Guid.NewGuid(),
                            UserId = booking.UserId,
                            BookingId = booking.BookingId,
                            TransactionType = LoyaltyTransactionType.Redeemed,
                            Points = -booking.LoyaltyPointsUsed, // Negative points for deduction
                            TransactionDate = DateTime.UtcNow,
                            Description = $"Points used for booking {booking.BookingId}",
                            ExpiryDate = DateTime.UtcNow.AddYears(1)
                        };

                        _context.LoyaltyPointsTransactions.Add(loyaltyDeductionTransaction);

                        // Update user's loyalty points balance (deduct used points)
                        booking.User.LoyaltyPointsBalance -= booking.LoyaltyPointsUsed;
                    }

                    // Award loyalty points (5 points per booking)
                    var loyaltyEarnedTransaction = new LoyaltyPointsTransaction
                    {
                        TransactionId = Guid.NewGuid(),
                        UserId = booking.UserId,
                        BookingId = booking.BookingId,
                        TransactionType = LoyaltyTransactionType.Earned,
                        Points = 5,
                        TransactionDate = DateTime.UtcNow,
                        Description = "Points earned from booking",
                        ExpiryDate = DateTime.UtcNow.AddYears(1)
                    };

                    _context.LoyaltyPointsTransactions.Add(loyaltyEarnedTransaction);

                    // Update user's loyalty points balance (add earned points)
                    booking.User.LoyaltyPointsBalance += 5;

                    // Update available quantity
                    booking.TicketType.AvailableQuantity -= booking.Quantity;

                    // Generate tickets
                    await GenerateTicketsAsync(booking);
                }
                else
                {
                    booking.PaymentStatus = PaymentStatus.Failed;
                    booking.Status = BookingStatus.Cancelled;
                }

                await _context.SaveChangesAsync();

                return new PaymentCallbackResult
                {
                    Success = true,
                    BookingId = booking.BookingId,
                    PaymentStatus = booking.PaymentStatus,
                    Message = "Callback processed successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing payment callback");
                return new PaymentCallbackResult
                {
                    Success = false,
                    Message = "Failed to process callback"
                };
            }
        }

        public async Task<PaymentStatusResult> GetPaymentStatusAsync(string bookingId)
        {
            try
            {
                var booking = await _context.Bookings
                    .FirstOrDefaultAsync(b => b.BookingId.ToString() == bookingId);

                if (booking == null)
                {
                    return new PaymentStatusResult
                    {
                        Success = false,
                        Message = "Booking not found"
                    };
                }

                return new PaymentStatusResult
                {
                    Success = true,
                    PaymentStatus = booking.PaymentStatus,
                    BookingStatus = booking.Status,
                    Message = "Status retrieved successfully"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting payment status for booking {BookingId}", bookingId);
                return new PaymentStatusResult
                {
                    Success = false,
                    Message = "Failed to get payment status"
                };
            }
        }



        private async Task GenerateTicketsAsync(Booking booking)
        {
            // This will be implemented with QR code generation
            // For now, create basic ticket records
            for (int i = 0; i < booking.Quantity; i++)
            {
                var ticket = new Ticket
                {
                    TicketId = Guid.NewGuid(),
                    TicketTypeId = booking.TicketTypeId,
                    BookingId = booking.BookingId,
                    TicketNumber = GenerateTicketNumber(),
                    Status = TicketStatus.Confirmed
                };

                _context.Tickets.Add(ticket);
            }
            
            // Save the tickets to the database
            await _context.SaveChangesAsync();
        }

        private string GenerateTicketNumber()
        {
            return $"TK{DateTime.UtcNow:yyyyMMdd}{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
        }
    }
}
