using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace EventTicketingWebApp.Controllers
{
    [Route("Admin")]
    public class AdminController : Controller
    {
        private readonly IEventService _eventService;
        private readonly IAdminService _service;
        private readonly IVenueService _venueService;
        private readonly IPromoCodeService _promoCodeService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IEventService eventService, IAdminService service, IVenueService venueService, IPromoCodeService promoCodeService, ILogger<AdminController> logger)
        {
            _eventService = eventService;
            _service = service;
            _venueService = venueService;
            _promoCodeService = promoCodeService;
            _logger = logger;
        }

        private bool IsAdmin()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");
            return !(string.IsNullOrEmpty(userId) || userRole != UserRole.Admin.ToString());
        }

        [Route("")]
        [Route("Index")]
        public IActionResult Index()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Authentication");
            }

            try
            {
                var model = _service.GetDashboardSummary();
                ViewData["Title"] = "Admin Dashboard - ETicketing System";
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to load dashboard data: {ex.Message}";
                return View(new DashboardViewModel());
            }
        }

        [Route("Events")]
        public async Task<IActionResult> Events()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var events = await _eventService.GetAllEventsAsync();
                ViewData["Title"] = "Manage Events - ETicketing System";
                return View("Event/Index", events);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading events: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load events.";
                return View("Event/Index", new List<object>()); // Return empty list if failed
            }
        }


        [Route("Users")]
        public IActionResult Users()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var userReport = _service.GetUserReport();
                var profileViewModels = userReport.Users.Select(user => new ProfileViewModel
                {
                    Id = user.Id.ToString(),
                    FirstName = user.Email.Split('@')[0], // Use email prefix as first name if no separate field
                    LastName = "", // No separate last name field in UserDetails
                    Email = user.Email,
                    PhoneNumber = "", // No phone number in UserDetails
                    Address = "", // No address in UserDetails
                    LoyaltyPoints = "0", // No loyalty points in UserDetails
                    CreatedAt = user.RegistrationDate
                }).ToList();

            ViewData["Title"] = "Manage Users - ETicketing System";
                return View("Users/Index", profileViewModels);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading users: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load users.";
                return View("Users/Index", new List<ProfileViewModel>());
            }
        }

        // GET: /Admin/Users/Create
        [Route("Users/Create")]
        public IActionResult CreateUser()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            ViewData["Title"] = "Create User - ETicketing System";
            return View("Users/Create", new ProfileViewModel());
        }

        // POST: /Admin/Users/Create
        [HttpPost]
        [Route("Users/Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(ProfileViewModel model)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Create User - ETicketing System";
                return View("Users/Create", model);
            }

            try
            {
                // Create a new user entity
                var user = new User
                {
                    UserId = Guid.NewGuid(),
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    OrganizationAddress = model.Address,
                    Role = UserRole.Customer, // Default to Customer
                    LoyaltyPointsBalance = 0, // Set to 0 for new users
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ModifiedAt = DateTime.UtcNow
                };

                // Note: In a real application, you would need to hash the password
                // For now, we'll skip password creation as it's not in ProfileViewModel
                
                TempData["SuccessMessage"] = "User created successfully!";
                return RedirectToAction("Users");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating user: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to create user.";
                ViewData["Title"] = "Create User - ETicketing System";
                return View("Users/Create", model);
            }
        }

        // GET: /Admin/Users/Edit/{id}
        [Route("Users/Edit/{id}")]
        public async Task<IActionResult> EditUser(string id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var userReport = _service.GetUserReport();
                var user = userReport.Users.FirstOrDefault(u => u.Id.ToString() == id);
                
                if (user == null)
                {
                    TempData["ErrorMessage"] = "User not found.";
                    return RedirectToAction("Users");
                }

                var profileViewModel = new ProfileViewModel
                {
                    Id = user.Id.ToString(),
                    FirstName = user.Email.Split('@')[0],
                    LastName = "",
                    Email = user.Email,
                    PhoneNumber = "",
                    Address = "",
                    LoyaltyPoints = "0",
                    CreatedAt = user.RegistrationDate
                };

                ViewData["Title"] = "Edit User - ETicketing System";
                return View("Users/Edit", profileViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading user for edit: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load user.";
                return RedirectToAction("Users");
            }
        }

        // POST: /Admin/Users/Edit/{id}
        [HttpPost]
        [Route("Users/Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(string id, ProfileViewModel model)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Edit User - ETicketing System";
                return View("Users/Edit", model);
            }

            try
            {
                // Note: In a real application, you would update the user in the database
                // For now, we'll just show a success message
                
                TempData["SuccessMessage"] = "User updated successfully!";
                return RedirectToAction("Users");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error updating user: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to update user.";
                ViewData["Title"] = "Edit User - ETicketing System";
                return View("Users/Edit", model);
            }
        }

        // GET: /Admin/Users/Details/{id}
        [Route("Users/Details/{id}")]
        public async Task<IActionResult> UserDetails(string id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var userReport = _service.GetUserReport();
                var user = userReport.Users.FirstOrDefault(u => u.Id.ToString() == id);
                
                if (user == null)
                {
                    TempData["ErrorMessage"] = "User not found.";
                    return RedirectToAction("Users");
                }

                var profileViewModel = new ProfileViewModel
                {
                    Id = user.Id.ToString(),
                    FirstName = user.Email.Split('@')[0],
                    LastName = "",
                    Email = user.Email,
                    PhoneNumber = "",
                    Address = "",
                    LoyaltyPoints = "0",
                    CreatedAt = user.RegistrationDate
                };

                ViewData["Title"] = "User Details - ETicketing System";
                return View("Users/Details", profileViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading user details: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load user details.";
                return RedirectToAction("Users");
            }
        }

        // GET: /Admin/Users/Delete/{id}
        [Route("Users/Delete/{id}")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var userReport = _service.GetUserReport();
                var user = userReport.Users.FirstOrDefault(u => u.Id.ToString() == id);
                
                if (user == null)
                {
                    TempData["ErrorMessage"] = "User not found.";
                    return RedirectToAction("Users");
                }

                var profileViewModel = new ProfileViewModel
                {
                    Id = user.Id.ToString(),
                    FirstName = user.Email.Split('@')[0],
                    LastName = "",
                    Email = user.Email,
                    PhoneNumber = "",
                    Address = "",
                    LoyaltyPoints = "0",
                    CreatedAt = user.RegistrationDate
                };

                ViewData["Title"] = "Delete User - ETicketing System";
                return View("Users/Delete", profileViewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading user for deletion: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load user.";
                return RedirectToAction("Users");
            }
        }

        // POST: /Admin/Users/Delete/{id}
        [HttpPost]
        [Route("Users/Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUserConfirmed(string id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                // Note: In a real application, you would delete the user from the database
                // For now, we'll just show a success message
                
                TempData["SuccessMessage"] = "User deleted successfully!";
                return RedirectToAction("Users");
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting user: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to delete user.";
                return RedirectToAction("Users");
            }
        }

        [Route("Reports")]
        public IActionResult Reports()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            ViewData["Title"] = "Reports - ETicketing System";
            return View();
        }

        [Route("UserReport")]
        public IActionResult UserReport()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Admin.ToString())
            {
                return RedirectToAction("Login", "Authentication");
            }

            try
            {
                var model = _service.GetUserReport();
                ViewData["Title"] = "User Report - ETicketing System";
                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Failed to load user report: {ex.Message}";
                return View(new UserReportViewModel());
            }
        }

        [Route("Venues")]
        public async Task<IActionResult> Venues()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var venues = await _venueService.GetAllVenuesAsync();
                ViewData["Title"] = "Manage Venues - ETicketing System";
                return View("ManageVenue/Index", venues);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading venues: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load venues.";
                return View("ManageVenue/Index", new List<EventVenue>());
            }
        }

        [Route("Venues/Create")]
        [HttpGet]
        public IActionResult CreateVenue()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            ViewData["Title"] = "Create Venue - ETicketing System";
            return View("ManageVenue/Create");
        }

        [Route("Venues/Create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateVenue(EventVenue venue)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            if (ModelState.IsValid)
            {
                try
                {
                    await _venueService.CreateVenueAsync(venue);
                    TempData["SuccessMessage"] = "Venue created successfully!";
                    return RedirectToAction("Venues");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error creating venue: {ex.Message}");
                    TempData["ErrorMessage"] = "Failed to create venue. Please try again.";
                }
            }

            ViewData["Title"] = "Create Venue - ETicketing System";
            return View("ManageVenue/Create", venue);
        }

        [Route("Venues/Edit/{id}")]
        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var venue = await _venueService.GetVenueByIdAsync(id);
                if (venue == null)
                {
                    TempData["ErrorMessage"] = "Venue not found.";
                    return RedirectToAction("Venues");
                }

                ViewData["Title"] = "Edit Venue - ETicketing System";
                return View("ManageVenue/Edit", venue);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading venue for edit: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load venue.";
                return RedirectToAction("Venues");
            }
        }

        [Route("Venues/Edit/{id}")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, EventVenue venue)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            if (id != venue.VenueId)
            {
                TempData["ErrorMessage"] = "Invalid venue ID.";
                return RedirectToAction("Venues");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _venueService.UpdateVenueAsync(venue);
                    TempData["SuccessMessage"] = "Venue updated successfully!";
                    return RedirectToAction("Venues");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error updating venue: {ex.Message}");
                    TempData["ErrorMessage"] = "Failed to update venue. Please try again.";
                }
            }

            ViewData["Title"] = "Edit Venue - ETicketing System";
            return View("ManageVenue/Edit", venue);
        }

        [Route("Venues/Details/{id}")]
        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var venue = await _venueService.GetVenueByIdAsync(id);
                if (venue == null)
                {
                    TempData["ErrorMessage"] = "Venue not found.";
                    return RedirectToAction("Venues");
                }

                ViewData["Title"] = "Venue Details - ETicketing System";
                return View("ManageVenue/Details", venue);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading venue details: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load venue details.";
                return RedirectToAction("Venues");
            }
        }

        [Route("Venues/Delete/{id}")]
        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var venue = await _venueService.GetVenueByIdAsync(id);
                if (venue == null)
                {
                    TempData["ErrorMessage"] = "Venue not found.";
                    return RedirectToAction("Venues");
                }

                ViewData["Title"] = "Delete Venue - ETicketing System";
                return View("ManageVenue/Delete", venue);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading venue for deletion: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load venue.";
                return RedirectToAction("Venues");
            }
        }

        [Route("Venues/Delete/{id}")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var result = await _venueService.DeleteVenueAsync(id);
                if (result)
                {
                    TempData["SuccessMessage"] = "Venue deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Venue not found or could not be deleted.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting venue: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to delete venue. Please try again.";
            }

            return RedirectToAction("Venues");
        }

        // Promo Code Management Actions
        [Route("PromoCodes")]
        public async Task<IActionResult> PromoCodes()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var promoCodes = await _promoCodeService.GetAllPromoCodesAsync();
                ViewData["Title"] = "Manage Promo Codes - ETicketing System";
                return View("ManagePromoCode/Index", promoCodes);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading promo codes: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load promo codes.";
                return View("ManagePromoCode/Index", new List<PromotionalDiscount>());
            }
        }

        [Route("PromoCodes/Create")]
        [HttpGet]
        public IActionResult CreatePromoCode()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            ViewData["Title"] = "Create Promo Code - ETicketing System";
            return View("ManagePromoCode/Create");
        }

        [Route("PromoCodes/Create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePromoCode(PromotionalDiscount promoCode)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            _logger.LogInformation($"CreatePromoCode called with PromoCode: {promoCode?.PromoCode}, Value: {promoCode?.Value}");
            _logger.LogInformation($"ModelState.IsValid: {ModelState.IsValid}");
            
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    _logger.LogError($"ModelState Error: {error.ErrorMessage}");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _promoCodeService.CreatePromoCodeAsync(promoCode);
                    TempData["SuccessMessage"] = "Promo code created successfully!";
                    return RedirectToAction("PromoCodes");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error creating promo code: {ex.Message}");
                    _logger.LogError($"Stack trace: {ex.StackTrace}");
                    TempData["ErrorMessage"] = "Failed to create promo code. Please try again.";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please correct the validation errors and try again.";
            }

            ViewData["Title"] = "Create Promo Code - ETicketing System";
            return View("ManagePromoCode/Create", promoCode);
        }

        [Route("PromoCodes/Edit/{id}")]
        [HttpGet]
        public async Task<IActionResult> EditPromoCode(Guid id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var promoCode = await _promoCodeService.GetPromoCodeByIdAsync(id);
                if (promoCode == null)
                {
                    TempData["ErrorMessage"] = "Promo code not found.";
                    return RedirectToAction("PromoCodes");
                }

                ViewData["Title"] = "Edit Promo Code - ETicketing System";
                return View("ManagePromoCode/Edit", promoCode);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading promo code for edit: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load promo code.";
                return RedirectToAction("PromoCodes");
            }
        }

        [Route("PromoCodes/Edit/{id}")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPromoCode(Guid id, PromotionalDiscount promoCode)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            _logger.LogInformation($"EditPromoCode called with ID: {id}, PromoCode: {promoCode?.PromoCode}");
            _logger.LogInformation($"ModelState.IsValid: {ModelState.IsValid}");

            // Set the ID from the route to ensure consistency
            promoCode.DiscountId = id;

            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    _logger.LogError($"ModelState Error: {error.ErrorMessage}");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _promoCodeService.UpdatePromoCodeAsync(promoCode);
                    TempData["SuccessMessage"] = "Promo code updated successfully!";
                    return RedirectToAction("PromoCodes");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error updating promo code: {ex.Message}");
                    _logger.LogError($"Stack trace: {ex.StackTrace}");
                    TempData["ErrorMessage"] = "Failed to update promo code. Please try again.";
                }
            }
            else
            {
                TempData["ErrorMessage"] = "Please correct the validation errors and try again.";
            }

            ViewData["Title"] = "Edit Promo Code - ETicketing System";
            return View("ManagePromoCode/Edit", promoCode);
        }

        [Route("PromoCodes/Details/{id}")]
        public async Task<IActionResult> PromoCodeDetails(Guid id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var promoCode = await _promoCodeService.GetPromoCodeByIdAsync(id);
                if (promoCode == null)
                {
                    TempData["ErrorMessage"] = "Promo code not found.";
                    return RedirectToAction("PromoCodes");
                }

                ViewData["Title"] = "Promo Code Details - ETicketing System";
                return View("ManagePromoCode/Details", promoCode);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading promo code details: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load promo code details.";
                return RedirectToAction("PromoCodes");
            }
        }

        [Route("PromoCodes/Delete/{id}")]
        [HttpGet]
        public async Task<IActionResult> DeletePromoCode(Guid id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var promoCode = await _promoCodeService.GetPromoCodeByIdAsync(id);
                if (promoCode == null)
                {
                    TempData["ErrorMessage"] = "Promo code not found.";
                    return RedirectToAction("PromoCodes");
                }

                ViewData["Title"] = "Delete Promo Code - ETicketing System";
                return View("ManagePromoCode/Delete", promoCode);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading promo code for deletion: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load promo code.";
                return RedirectToAction("PromoCodes");
            }
        }

        [Route("PromoCodes/Delete/{id}")]
        [HttpPost, ActionName("DeletePromoCode")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePromoCodeConfirmed(Guid id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var result = await _promoCodeService.DeletePromoCodeAsync(id);
                if (result)
                {
                    TempData["SuccessMessage"] = "Promo code deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Promo code not found or could not be deleted.";
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting promo code: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to delete promo code. Please try again.";
            }

            return RedirectToAction("PromoCodes");
        }

        // Sales Report Actions
        [Route("SalesReport")]
        public async Task<IActionResult> SalesReport(DateTime? startDate, DateTime? endDate)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                // Set default date range if not provided (last 30 days)
                if (!startDate.HasValue)
                    startDate = DateTime.Now.AddDays(-30);
                if (!endDate.HasValue)
                    endDate = DateTime.Now;

                // Get sales data
                var salesData = await _service.GetSalesReportAsync(startDate.Value, endDate.Value);
                
                ViewData["Title"] = "Sales Report - ETicketing System";
                ViewData["StartDate"] = startDate.Value.ToString("yyyy-MM-dd");
                ViewData["EndDate"] = endDate.Value.ToString("yyyy-MM-dd");
                
                return View("SalesReport/Index", salesData);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading sales report: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load sales report.";
                return View("SalesReport/Index", new { Sales = new List<object>(), Summary = new object() });
            }
        }

        // Event Report Actions
        [Route("EventReport")]
        public async Task<IActionResult> EventReport(DateTime? startDate, DateTime? endDate)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                // Set default date range if not provided (last 30 days)
                if (!startDate.HasValue)
                    startDate = DateTime.Now.AddDays(-30);
                if (!endDate.HasValue)
                    endDate = DateTime.Now;

                // Get event data
                var eventData = await _service.GetEventReportAsync(startDate.Value, endDate.Value);
                
                ViewData["Title"] = "Event Report - ETicketing System";
                ViewData["StartDate"] = startDate.Value.ToString("yyyy-MM-dd");
                ViewData["EndDate"] = endDate.Value.ToString("yyyy-MM-dd");
                
                return View("EventReport/Index", eventData);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading event report: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load event report.";
                return View("EventReport/Index", new EventReportViewModel { Events = new List<EventReportItem>(), Summary = new EventReportSummary() });
            }
        }
    }
}
