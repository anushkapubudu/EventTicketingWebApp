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
                return View("Event/Index", new List<object>());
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
                    FirstName = user.Email.Split('@')[0],
                    LastName = "",
                    Email = user.Email,
                    PhoneNumber = "",
                    Address = "",
                    LoyaltyPoints = "0",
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

        [Route("Users/Create")]
        public IActionResult CreateUser()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            ViewData["Title"] = "Create User - ETicketing System";
            return View("Users/Create", new ProfileViewModel());
        }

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
                var user = new User
                {
                    UserId = Guid.NewGuid(),
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber,
                    OrganizationAddress = model.Address,
                    Role = UserRole.Customer,
                    LoyaltyPointsBalance = 0,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    ModifiedAt = DateTime.UtcNow
                };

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

        [HttpPost]
        [Route("Users/Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUserConfirmed(string id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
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
            
            var promoCode = new PromotionalDiscount
            {
                ValidFrom = DateTimeHelper.Utils.GetDefaultStartDate(),
                ValidTo = DateTimeHelper.Utils.GetDefaultEndDate()
            };
            
            return View("ManagePromoCode/Create", promoCode);
        }

        [Route("PromoCodes/Create")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePromoCodePost()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            var promoCode = new PromotionalDiscount();
            
            var promoCodeValue = Request.Form["PromoCode"].FirstOrDefault();
            var descriptionValue = Request.Form["Description"].FirstOrDefault();
            var valueValue = Request.Form["Value"].FirstOrDefault();
            var validFromValue = Request.Form["ValidFrom"].FirstOrDefault();
            var validToValue = Request.Form["ValidTo"].FirstOrDefault();
            var totalUsageLimitValue = Request.Form["TotalUsageLimit"].FirstOrDefault();
            var perUserLimitValue = Request.Form["PerUserLimit"].FirstOrDefault();
            
            if (!string.IsNullOrEmpty(promoCodeValue))
                promoCode.PromoCode = promoCodeValue;
            
            if (!string.IsNullOrEmpty(descriptionValue))
                promoCode.Description = descriptionValue;
            
            if (!string.IsNullOrEmpty(valueValue) && decimal.TryParse(valueValue, out decimal value))
                promoCode.Value = value;
            
            if (!string.IsNullOrEmpty(validFromValue) && DateTime.TryParse(validFromValue, out DateTime validFrom))
                promoCode.ValidFrom = validFrom;
            
            if (!string.IsNullOrEmpty(validToValue) && DateTime.TryParse(validToValue, out DateTime validTo))
                promoCode.ValidTo = validTo;
            
            if (!string.IsNullOrEmpty(totalUsageLimitValue) && int.TryParse(totalUsageLimitValue, out int totalUsageLimit))
                promoCode.TotalUsageLimit = totalUsageLimit;
            
            if (!string.IsNullOrEmpty(perUserLimitValue) && int.TryParse(perUserLimitValue, out int perUserLimit))
                promoCode.PerUserLimit = perUserLimit;
            
            TryValidateModel(promoCode);
            
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Create Promo Code - ETicketing System";
                return View("ManagePromoCode/Create", promoCode);
            }

            try
            {
                await _promoCodeService.CreatePromoCodeAsync(promoCode);
                TempData["SuccessMessage"] = $"Promo code '{promoCode.PromoCode}' created successfully!";
                return RedirectToAction("PromoCodes");
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"Validation error creating promo code: {ex.Message}");
                TempData["ErrorMessage"] = ex.Message;
                ViewData["Title"] = "Create Promo Code - ETicketing System";
                return View("ManagePromoCode/Create", promoCode);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning($"Business rule violation creating promo code: {ex.Message}");
                TempData["ErrorMessage"] = ex.Message;
                ViewData["Title"] = "Create Promo Code - ETicketing System";
                return View("ManagePromoCode/Create", promoCode);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error creating promo code: {ex.Message}");
                _logger.LogError($"Stack trace: {ex.StackTrace}");
                TempData["ErrorMessage"] = "An unexpected error occurred while creating the promo code. Please try again or contact support if the problem persists.";
                ViewData["Title"] = "Create Promo Code - ETicketing System";
                return View("ManagePromoCode/Create", promoCode);
            }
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

        [Route("PromoCodes/EditPromoCodePost/{id}")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPromoCodePost(Guid id)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            var promoCode = new PromotionalDiscount();
            promoCode.DiscountId = id;
            
            var promoCodeValue = Request.Form["PromoCode"].FirstOrDefault();
            var descriptionValue = Request.Form["Description"].FirstOrDefault();
            var valueValue = Request.Form["Value"].FirstOrDefault();
            var validFromValue = Request.Form["ValidFrom"].FirstOrDefault();
            var validToValue = Request.Form["ValidTo"].FirstOrDefault();
            var totalUsageLimitValue = Request.Form["TotalUsageLimit"].FirstOrDefault();
            var perUserLimitValue = Request.Form["PerUserLimit"].FirstOrDefault();
            
            if (!string.IsNullOrEmpty(promoCodeValue))
                promoCode.PromoCode = promoCodeValue;
            
            if (!string.IsNullOrEmpty(descriptionValue))
                promoCode.Description = descriptionValue;
            
            if (!string.IsNullOrEmpty(valueValue) && decimal.TryParse(valueValue, out decimal value))
                promoCode.Value = value;
            
            if (!string.IsNullOrEmpty(validFromValue) && DateTime.TryParse(validFromValue, out DateTime validFrom))
                promoCode.ValidFrom = validFrom;
            
            if (!string.IsNullOrEmpty(validToValue) && DateTime.TryParse(validToValue, out DateTime validTo))
                promoCode.ValidTo = validTo;
            
            if (!string.IsNullOrEmpty(totalUsageLimitValue) && int.TryParse(totalUsageLimitValue, out int totalUsageLimit))
                promoCode.TotalUsageLimit = totalUsageLimit;
            
            if (!string.IsNullOrEmpty(perUserLimitValue) && int.TryParse(perUserLimitValue, out int perUserLimit))
                promoCode.PerUserLimit = perUserLimit;
            
            TryValidateModel(promoCode);

            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Edit Promo Code - ETicketing System";
                return View("ManagePromoCode/Edit", promoCode);
            }

            try
            {
                await _promoCodeService.UpdatePromoCodeAsync(promoCode);
                TempData["SuccessMessage"] = $"Promo code '{promoCode.PromoCode}' updated successfully!";
                return RedirectToAction("PromoCodes");
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Promo code not found for edit: {ex.Message}");
                TempData["ErrorMessage"] = "The promo code you're trying to edit was not found. It may have been deleted.";
                return RedirectToAction("PromoCodes");
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning($"Validation error updating promo code: {ex.Message}");
                TempData["ErrorMessage"] = ex.Message;
                ViewData["Title"] = "Edit Promo Code - ETicketing System";
                return View("ManagePromoCode/Edit", promoCode);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning($"Business rule violation updating promo code: {ex.Message}");
                TempData["ErrorMessage"] = ex.Message;
                ViewData["Title"] = "Edit Promo Code - ETicketing System";
                return View("ManagePromoCode/Edit", promoCode);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error updating promo code: {ex.Message}");
                _logger.LogError($"Stack trace: {ex.StackTrace}");
                TempData["ErrorMessage"] = "An unexpected error occurred while updating the promo code. Please try again or contact support if the problem persists.";
                ViewData["Title"] = "Edit Promo Code - ETicketing System";
                return View("ManagePromoCode/Edit", promoCode);
            }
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
                var promoCode = await _promoCodeService.GetPromoCodeByIdAsync(id);
                var promoCodeName = promoCode?.PromoCode ?? "Unknown";

                var result = await _promoCodeService.DeletePromoCodeAsync(id);
                if (result)
                {
                    TempData["SuccessMessage"] = $"Promo code '{promoCodeName}' deleted successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Promo code not found or could not be deleted.";
                }
            }
            catch (KeyNotFoundException ex)
            {
                _logger.LogWarning($"Promo code not found for deletion: {ex.Message}");
                TempData["ErrorMessage"] = "The promo code you're trying to delete was not found. It may have already been deleted.";
            }
            catch (Exception ex)
            {
                _logger.LogError($"Unexpected error deleting promo code: {ex.Message}");
                _logger.LogError($"Stack trace: {ex.StackTrace}");
                TempData["ErrorMessage"] = "An unexpected error occurred while deleting the promo code. Please try again or contact support if the problem persists.";
            }

            return RedirectToAction("PromoCodes");
        }

        [Route("SalesReport")]
        public async Task<IActionResult> SalesReport(DateTime? startDate, DateTime? endDate)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                if (!startDate.HasValue)
                    startDate = DateTime.Now.AddDays(-30);
                if (!endDate.HasValue)
                    endDate = DateTime.Now;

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

        [Route("EventReport")]
        public async Task<IActionResult> EventReport(DateTime? startDate, DateTime? endDate)
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                if (!startDate.HasValue)
                    startDate = DateTime.Now.AddDays(-30);
                if (!endDate.HasValue)
                    endDate = DateTime.Now;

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