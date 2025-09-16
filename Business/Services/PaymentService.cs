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

        public PaymentService(ApplicationDbContext context, IConfiguration configuration, ILogger<PaymentService> logger)
        {
            _context = context;
            _configuration = configuration;
            _logger = logger;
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
                    LoyaltyPointsDiscount = request.LoyaltyPointsUsed, // 1 point = 1 LKR
                    TotalAmount = request.TotalAmount,
                    PaymentStatus = PaymentStatus.Pending,
                    Status = BookingStatus.Pending,
                    DiscountId = request.DiscountId
                };

                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                // Generate PayHere form data
                var payHereConfig = _configuration.GetSection("PaymentGateway:PayHere");
                var isSandbox = payHereConfig.GetValue<bool>("IsSandbox");
                var baseUrl = isSandbox 
                    ? payHereConfig.GetValue<string>("SandboxUrl") 
                    : payHereConfig.GetValue<string>("ProductionUrl");

                var merchantId = payHereConfig.GetValue<string>("MerchantId");
                var merchantSecret = payHereConfig.GetValue<string>("MerchantSecret");
                var returnUrl = payHereConfig.GetValue<string>("ReturnUrl");
                var cancelUrl = payHereConfig.GetValue<string>("CancelUrl");
                var notifyUrl = payHereConfig.GetValue<string>("NotifyUrl");

                // Generate hash according to PayHere documentation
                // hash = to_upper_case(md5(merchant_id + order_id + amount + currency + to_upper_case(md5(merchant_secret))))
                var orderId = booking.BookingId.ToString();
                var amount = booking.TotalAmount.ToString("F2");
                var currency = "LKR";
                
                // First hash the merchant secret
                var hashedSecret = ComputeMD5Hash(merchantSecret).ToUpper();
                // Then create the hash string with the hashed secret
                var hashString = merchantId + orderId + amount + currency + hashedSecret;
                var hash = ComputeMD5Hash(hashString).ToUpper();

                // Log all values for debugging
                _logger.LogInformation("PayHere Payment Initiation:");
                _logger.LogInformation("MerchantId: {MerchantId}", merchantId);
                _logger.LogInformation("OrderId: {OrderId}", orderId);
                _logger.LogInformation("Amount: {Amount}", amount);
                _logger.LogInformation("Currency: {Currency}", currency);
                _logger.LogInformation("MerchantSecret (first 10 chars): {MerchantSecret}", merchantSecret?.Substring(0, Math.Min(10, merchantSecret?.Length ?? 0)));
                _logger.LogInformation("HashedSecret: {HashedSecret}", hashedSecret);
                _logger.LogInformation("HashString: {HashString}", hashString);
                _logger.LogInformation("Final Hash: {Hash}", hash);

                return new PaymentInitiationResult
                {
                    Success = true,
                    BookingId = booking.BookingId,
                    PaymentUrl = baseUrl,
                    Message = "Payment initiated successfully",
                    
                    // PayHere form data
                    MerchantId = merchantId,
                    ReturnUrl = returnUrl,
                    CancelUrl = cancelUrl,
                    NotifyUrl = notifyUrl,
                    FirstName = request.CustomerFirstName ?? "",
                    LastName = request.CustomerLastName ?? "",
                    Email = request.CustomerEmail ?? "",
                    Phone = request.CustomerPhone ?? "",
                    Address = request.CustomerAddress ?? "",
                    City = request.CustomerCity ?? "",
                    Country = "Sri Lanka",
                    OrderId = orderId,
                    Items = $"Event Ticket - {request.EventTitle ?? "Unknown Event"}",
                    Currency = currency,
                    Amount = amount,
                    Hash = hash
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
                // Verify the callback signature
                if (!VerifyPayHereSignature(callback))
                {
                    return new PaymentCallbackResult
                    {
                        Success = false,
                        Message = "Invalid signature"
                    };
                }

                var booking = await _context.Bookings
                    .Include(b => b.User)
                    .Include(b => b.Tickets)
                    .FirstOrDefaultAsync(b => b.BookingId.ToString() == callback.OrderId);

                if (booking == null)
                {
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
                        PaymentMethod = PaymentMethod.CreditCard, // Default, can be enhanced
                        Status = TransactionStatus.Completed,
                        ResponseCode = callback.Status
                    };

                    _context.Transactions.Add(transaction);

                    // Award loyalty points (5 points per booking)
                    var loyaltyTransaction = new LoyaltyPointsTransaction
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

                    _context.LoyaltyPointsTransactions.Add(loyaltyTransaction);

                    // Update user's loyalty points balance
                    booking.User.LoyaltyPointsBalance += 5;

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


        private bool VerifyPayHereSignature(PaymentCallbackModel callback)
        {
            var payHereConfig = _configuration.GetSection("PaymentGateway:PayHere");
            var merchantSecret = payHereConfig.GetValue<string>("MerchantSecret");

            // According to PayHere documentation:
            // md5sig = strtoupper(md5(merchant_id + order_id + payhere_amount + payhere_currency + status_code + strtoupper(md5(merchant_secret))))
            var hashedSecret = ComputeMD5Hash(merchantSecret).ToUpper();
            var hashString = callback.MerchantId + callback.OrderId + callback.PayHereAmount + callback.PayHereCurrency + callback.StatusCode + hashedSecret;
            var expectedHash = ComputeMD5Hash(hashString).ToUpper();

            return expectedHash.Equals(callback.Md5Sig, StringComparison.OrdinalIgnoreCase);
        }

        private string ComputeMD5Hash(string input)
        {
            using var md5 = MD5.Create();
            var inputBytes = Encoding.UTF8.GetBytes(input);
            var hashBytes = md5.ComputeHash(inputBytes);
            return Convert.ToHexString(hashBytes);
        }

        private Task GenerateTicketsAsync(Booking booking)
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
            
            return Task.CompletedTask;
        }

        private string GenerateTicketNumber()
        {
            return $"TK{DateTime.UtcNow:yyyyMMdd}{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
        }
    }
}
