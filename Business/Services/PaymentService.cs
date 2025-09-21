using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Repository.Interface;
using System.Security.Cryptography;
using System.Text;

namespace EventTicketingWebApp.Business.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaymentService> _logger;
        private readonly PayHereHelper _payHereHelper;
        private readonly IEmailService _emailService;

        public PaymentService(IPaymentRepository paymentRepository, IConfiguration configuration, ILogger<PaymentService> logger, PayHereHelper payHereHelper, IEmailService emailService)
        {
            _paymentRepository = paymentRepository ?? throw new ArgumentNullException(nameof(paymentRepository));
            _configuration = configuration;
            _logger = logger;
            _payHereHelper = payHereHelper;
            _emailService = emailService ?? throw new ArgumentNullException(nameof(emailService));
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

                var success = await _paymentRepository.AddBookingAsync(booking);
                if (!success)
                {
                    _logger.LogError("Failed to create booking for payment initiation");
                    return new PaymentInitiationResult { Success = false, Message = "Failed to create booking" };
                }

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

                var booking = await _paymentRepository.GetBookingWithUserAndTicketsAsync(Guid.Parse(callback.OrderId));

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

                    await _paymentRepository.AddTransactionAsync(transaction);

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

                        await _paymentRepository.AddLoyaltyPointsTransactionAsync(loyaltyDeductionTransaction);

                        // Update user's loyalty points balance (deduct used points)
                        if (booking.User != null)
                        {
                            booking.User.LoyaltyPointsBalance -= booking.LoyaltyPointsUsed;
                        }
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

                    await _paymentRepository.AddLoyaltyPointsTransactionAsync(loyaltyEarnedTransaction);

                    // Update user's loyalty points balance (add earned points)
                    if (booking.User != null)
                    {
                        booking.User.LoyaltyPointsBalance += 5;
                    }

                    // Update available quantity
                    if (booking.TicketType != null)
                    {
                        booking.TicketType.AvailableQuantity -= booking.Quantity;
                    }

                    // Generate tickets
                    await GenerateTicketsAsync(booking);
                }
                else
                {
                    booking.PaymentStatus = PaymentStatus.Failed;
                    booking.Status = BookingStatus.Cancelled;
                }

                var updateResult = await _paymentRepository.UpdateBookingAsync(booking);
                if (!updateResult)
                {
                    _logger.LogError("Failed to update booking for OrderId: {OrderId}", callback.OrderId);
                    return new PaymentCallbackResult
                    {
                        Success = false,
                        Message = "Failed to update booking"
                    };
                }

                _logger.LogInformation("Successfully processed payment callback for OrderId: {OrderId}, PaymentStatus: {PaymentStatus}, BookingStatus: {BookingStatus}", 
                    callback.OrderId, booking.PaymentStatus, booking.Status);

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
                var booking = await _paymentRepository.GetBookingByIdAsync(Guid.Parse(bookingId));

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
            try
            {
                _logger.LogInformation("Generating tickets for booking {BookingId}", booking.BookingId);
                
                var tickets = new List<Ticket>();
                var ticketEmailData = new List<TicketEmailData>();
                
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

                    tickets.Add(ticket);
                }
                
                // Save the tickets to the database first
                await _paymentRepository.AddTicketsAsync(tickets);
                
                // Now generate PDFs and prepare email data
                if (booking.User != null && booking.TicketType?.Event != null)
                {
                    foreach (var ticket in tickets)
                    {
                        try
                        {
                            // Generate ticket data for QR code
                            var ticketData = QrCodeHelper.GenerateTicketData(
                                ticket.TicketId,
                                booking.TicketType.Event.Title,
                                booking.TicketType.Event.Date,
                                booking.TicketType.Name,
                                $"{booking.User.FirstName} {booking.User.LastName}"
                            );

                            // Generate QR code
                            var qrCodeBytes = QrCodeHelper.GenerateQrCode(ticketData);

                            // Prepare PDF data
                            var pdfData = new TicketPdfData
                            {
                                TicketId = ticket.TicketId,
                                BookingId = ticket.BookingId,
                                EventTitle = booking.TicketType.Event.Title,
                                EventDate = booking.TicketType.Event.Date,
                                Venue = booking.TicketType.Event.Venue?.Name ?? "TBA",
                                TicketType = booking.TicketType.Name,
                                Price = booking.TicketType.Price,
                                CustomerName = $"{booking.User.FirstName} {booking.User.LastName}",
                                CustomerEmail = booking.User.Email,
                                CustomerPhone = booking.User.PhoneNumber ?? "N/A",
                                PurchaseDate = booking.BookingDate
                            };

                            // Generate PDF
                            var pdfBytes = PdfHelper.GenerateTicketPdf(pdfData, qrCodeBytes);

                            // Add to email data
                            ticketEmailData.Add(new TicketEmailData
                            {
                                TicketId = ticket.TicketId,
                                TicketNumber = ticket.TicketNumber,
                                EventTitle = booking.TicketType.Event.Title,
                                EventDate = booking.TicketType.Event.Date,
                                Venue = booking.TicketType.Event.Venue?.Name ?? "TBA",
                                TicketType = booking.TicketType.Name,
                                Price = booking.TicketType.Price,
                                PdfBytes = pdfBytes
                            });
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Error generating PDF for ticket {TicketId}", ticket.TicketId);
                        }
                    }

                    // Send email with tickets
                    if (ticketEmailData.Any())
                    {
                        var customerName = $"{booking.User.FirstName} {booking.User.LastName}";
                        var emailSent = await _emailService.SendTicketEmailAsync(booking.User.Email, customerName, ticketEmailData);
                        
                        if (emailSent)
                        {
                            _logger.LogInformation("Ticket email sent successfully to {Email} for booking {BookingId}", booking.User.Email, booking.BookingId);
                        }
                        else
                        {
                            _logger.LogWarning("Failed to send ticket email to {Email} for booking {BookingId}", booking.User.Email, booking.BookingId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating tickets for booking {BookingId}", booking.BookingId);
                throw;
            }
        }

        private string GenerateTicketNumber()
        {
            return $"TK{DateTime.UtcNow:yyyyMMdd}{Guid.NewGuid().ToString("N")[..8].ToUpper()}";
        }
    }
}
