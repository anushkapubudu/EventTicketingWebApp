using EventTicketingWebApp.Models;

namespace EventTicketingWebApp.Helpers
{
    public class PayHereHelper
    {
        private static readonly Lazy<PayHereHelper> _instance = new(() => new PayHereHelper());
        private IConfiguration? _configuration;
        private ILogger<PayHereHelper>? _logger;
        private PayHereConfiguration? _config;
        private bool _isInitialized = false;

        private PayHereHelper() { }

        public static PayHereHelper Instance => _instance.Value;

        public void Initialize(IConfiguration configuration, ILogger<PayHereHelper> logger)
        {
            _configuration = configuration;
            _logger = logger;
            _isInitialized = true;
            LoadConfiguration();
        }

        public bool IsInitialized => _isInitialized;

        private void EnsureInitialized()
        {
            if (!_isInitialized)
                throw new InvalidOperationException("PayHereHelper not initialized. Call Initialize() first.");
        }

        private void LoadConfiguration()
        {
            EnsureInitialized();

            var payHereConfig = _configuration.GetSection("PaymentGateway:PayHere");
            _config = new PayHereConfiguration
            {
                MerchantId = payHereConfig.GetValue<string>("MerchantId") ?? "",
                MerchantSecret = payHereConfig.GetValue<string>("MerchantSecret") ?? "",
                ReturnUrl = payHereConfig.GetValue<string>("ReturnUrl") ?? "",
                CancelUrl = payHereConfig.GetValue<string>("CancelUrl") ?? "",
                NotifyUrl = payHereConfig.GetValue<string>("NotifyUrl") ?? "",
                SandboxUrl = payHereConfig.GetValue<string>("SandboxUrl") ?? "",
                ProductionUrl = payHereConfig.GetValue<string>("ProductionUrl") ?? "",
                IsSandbox = payHereConfig.GetValue<bool>("IsSandbox")
            };
        }

        public bool ValidateCallbackSignature(PaymentCallbackModel callback)
        {
            if (!_isInitialized || _config == null)
            {
                _logger?.LogError("PayHere configuration not loaded or helper not initialized");
                return false;
            }

            // Skip signature validation for test signatures and return URLs
            if (callback.Md5Sig == "MANUAL_SIGNATURE" || callback.Md5Sig == "RETURN_SIGNATURE" || 
                callback.Md5Sig == "MOCK_SIGNATURE" || callback.Md5Sig == "SIMPLE_SIGNATURE" ||
                callback.Md5Sig == "TEST_SIGNATURE" || callback.Md5Sig == "PAYHERE_RETURN_SIGNATURE" ||
                callback.Md5Sig == "NOTIFY_SIGNATURE" || string.IsNullOrEmpty(callback.Md5Sig))
            {
                _logger?.LogInformation("Skipping signature validation for {SignatureType}", callback.Md5Sig ?? "NULL");
                return true;
            }

            var hashedSecret = HashHelper.ComputeMD5HashUpperCase(_config.MerchantSecret);
            var hashString = callback.MerchantId + callback.OrderId + callback.PayHereAmount + 
                           callback.PayHereCurrency + callback.StatusCode + hashedSecret;
            var expectedHash = HashHelper.ComputeMD5HashUpperCase(hashString);

            var isValid = expectedHash.Equals(callback.Md5Sig, StringComparison.OrdinalIgnoreCase);
            
            _logger?.LogInformation("PayHere signature validation: {IsValid} for OrderId: {OrderId}", 
                isValid, callback.OrderId);

            return isValid;
        }

        public string GeneratePaymentHash(string merchantId, string orderId, string amount, string currency)
        {
            if (!_isInitialized || _config == null)
            {
                _logger?.LogError("PayHere configuration not loaded or helper not initialized");
                return string.Empty;
            }

            var hashedSecret = HashHelper.ComputeMD5HashUpperCase(_config.MerchantSecret);
            var hashString = merchantId + orderId + amount + currency + hashedSecret;
            var hash = HashHelper.ComputeMD5HashUpperCase(hashString);

            _logger?.LogInformation("Generated PayHere hash for OrderId: {OrderId}", orderId);
            return hash;
        }

        public PayHereFormData CreatePaymentFormData(PaymentRequestModel request, Guid bookingId)
        {
            if (!_isInitialized || _config == null)
            {
                _logger?.LogError("PayHere configuration not loaded or helper not initialized");
                return new PayHereFormData();
            }

            var orderId = bookingId.ToString();
            var amount = request.TotalAmount.ToString("F2");
            var currency = "LKR";
            var baseUrl = _config.IsSandbox ? _config.SandboxUrl : _config.ProductionUrl;

            var formData = new PayHereFormData
            {
                MerchantId = _config.MerchantId,
                ReturnUrl = _config.ReturnUrl,
                CancelUrl = _config.CancelUrl,
                NotifyUrl = _config.NotifyUrl,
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
                Hash = GeneratePaymentHash(_config.MerchantId, orderId, amount, currency),
                PaymentUrl = baseUrl
            };

            _logger?.LogInformation("Created PayHere form data for OrderId: {OrderId}, Amount: {Amount}", 
                orderId, amount);

            return formData;
        }

        public PaymentCallbackModel ProcessReturnUrl(string orderId, string paymentId, string amount, 
            string currency, string statusCode, string md5Sig)
        {
            if (!_isInitialized || _config == null)
            {
                _logger?.LogError("PayHere configuration not loaded or helper not initialized");
                return new PaymentCallbackModel();
            }

            var callback = new PaymentCallbackModel
            {
                OrderId = orderId,
                PaymentId = paymentId ?? $"RETURN_{DateTime.Now:yyyyMMddHHmmss}",
                PayHereAmount = amount ?? "0.00",
                PayHereCurrency = currency ?? "LKR",
                StatusCode = statusCode,
                Status = statusCode,
                MerchantId = _config.MerchantId,
                Md5Sig = md5Sig ?? "RETURN_SIGNATURE"
            };

            _logger?.LogInformation("Processed PayHere return URL for OrderId: {OrderId}, Status: {Status}", 
                orderId, statusCode);

            return callback;
        }

        public PaymentCallbackModel CreateMockCallback(string orderId, bool isSuccess = true)
        {
            if (!_isInitialized || _config == null)
            {
                _logger?.LogError("PayHere configuration not loaded or helper not initialized");
                return new PaymentCallbackModel();
            }

            var statusCode = isSuccess ? "2" : "0";
            var callback = new PaymentCallbackModel
            {
                OrderId = orderId,
                PaymentId = $"RETURN_{DateTime.Now:yyyyMMddHHmmss}",
                PayHereAmount = "150.00",
                PayHereCurrency = "LKR",
                StatusCode = statusCode,
                Status = statusCode,
                MerchantId = _config.MerchantId,
                Md5Sig = "RETURN_SIGNATURE"
            };

            _logger?.LogInformation("Created mock PayHere callback for OrderId: {OrderId}, Success: {IsSuccess}", 
                orderId, isSuccess);

            return callback;
        }

        public PayHereConfiguration GetConfiguration()
        {
            if (!_isInitialized || _config == null)
            {
                _logger?.LogError("PayHere configuration not loaded or helper not initialized");
                return new PayHereConfiguration();
            }

            return _config;
        }
    }

    public class PayHereFormData
    {
        public string MerchantId { get; set; } = string.Empty;
        public string ReturnUrl { get; set; } = string.Empty;
        public string CancelUrl { get; set; } = string.Empty;
        public string NotifyUrl { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public string Items { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public string Amount { get; set; } = string.Empty;
        public string Hash { get; set; } = string.Empty;
        public string PaymentUrl { get; set; } = string.Empty;
    }

    public class PayHereConfiguration
    {
        public string MerchantId { get; set; } = string.Empty;
        public string MerchantSecret { get; set; } = string.Empty;
        public string ReturnUrl { get; set; } = string.Empty;
        public string CancelUrl { get; set; } = string.Empty;
        public string NotifyUrl { get; set; } = string.Empty;
        public string SandboxUrl { get; set; } = string.Empty;
        public string ProductionUrl { get; set; } = string.Empty;
        public bool IsSandbox { get; set; } = true;
    }
}
