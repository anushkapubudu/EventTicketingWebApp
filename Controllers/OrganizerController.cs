using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Services.Interfaces;
using EventTicketingWebApp.Data.Entities;
using System.Security.Claims;

namespace EventTicketingWebApp.Controllers
{
   
    public class OrganizerController : Controller
    {
        private readonly IOrganizerService _organizerService;
        private readonly ILogger<OrganizerController> _logger;

        public OrganizerController(IOrganizerService organizerService, ILogger<OrganizerController> logger)
        {
            _organizerService = organizerService;
            _logger = logger;
        }

        private Guid GetCurrentOrganizerId()
        {
            // Try different claim types that might contain the user ID
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
                             User.FindFirst("UserId")?.Value ??
                             User.FindFirst("sub")?.Value;

            if (Guid.TryParse(userIdClaim, out Guid userId))
            {
                return userId;
            }
            throw new UnauthorizedAccessException("User ID not found in claims");
        }

        // Dashboard
        [HttpGet]
        [Route("Organizer")]
        [Route("Organizer/Index")]
        [Route("Organizer/Dashboard")]
        public IActionResult Index()
        {
            try
            {
                var organizerId = GetCurrentOrganizerId();
                var dashboardData = _organizerService.GetDashboardData(organizerId);

                if (dashboardData == null)
                {
                    TempData["ErrorMessage"] = "Unable to load dashboard data.";
                    return View(new OrganizerDashboardViewModel { OrganizerId = organizerId });
                }

                // Set organizer name from session or claims
                if (string.IsNullOrEmpty(dashboardData.OrganizerName))
                {
                    dashboardData.OrganizerName = User.FindFirst(ClaimTypes.Name)?.Value ??
                                                 HttpContext.Session.GetString("UserFullName") ??
                                                 "Organizer";
                }

                return View(dashboardData);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading organizer dashboard");
                TempData["ErrorMessage"] = "An error occurred while loading your dashboard.";
                return View(new OrganizerDashboardViewModel());
            }
        }

        // My Events
        [HttpGet]
        [Route("Organizer/MyEvents")]
        public IActionResult MyEvents()
        {
            try
            {
                var organizerId = GetCurrentOrganizerId();
                var events = _organizerService.GetOrganizerEvents(organizerId);
                return View(events ?? new List<EventSummary>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading organizer events");
                TempData["ErrorMessage"] = "Unable to load your events.";
                return View(new List<EventSummary>());
            }
        }

        // Create Event - GET
        [HttpGet]
        [Route("Organizer/CreateEvent")]
        public IActionResult CreateEvent()
        {
            try
            {
                var organizerId = GetCurrentOrganizerId();
                var model = new EventsViewModel
                {
                    EventId = Guid.NewGuid(),
                    OrganizerId = organizerId,
                    Date = DateTime.Now.AddDays(7), // Default to next week
                    Status = "Draft",
                    ExpectedCapacity = 100,
                    Categories = _organizerService.GetCategoryDropdownItems(),
                    Venues = _organizerService.GetVenueDropdownItems()
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading create event page");
                TempData["ErrorMessage"] = "Unable to load the event creation form.";
                return RedirectToAction(nameof(Index));
            }
        }

        // Create Event - POST
        [HttpPost]
        [Route("Organizer/CreateEvent")]
        [ValidateAntiForgeryToken]
        public IActionResult CreateEvent(EventsViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    model.Categories = _organizerService.GetCategoryDropdownItems();
                    model.Venues = _organizerService.GetVenueDropdownItems();
                    return View(model);
                }

                model.OrganizerId = GetCurrentOrganizerId();

                var result = _organizerService.CreateEvent(model);

                if (result)
                {
                    TempData["SuccessMessage"] = "Event created successfully!";
                    return RedirectToAction(nameof(MyEvents));
                }
                else
                {
                    ModelState.AddModelError("", "Failed to create event. Please try again.");
                    model.Categories = _organizerService.GetCategoryDropdownItems();
                    model.Venues = _organizerService.GetVenueDropdownItems();
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating event");
                ModelState.AddModelError("", "An error occurred while creating the event.");
                model.Categories = _organizerService.GetCategoryDropdownItems();
                model.Venues = _organizerService.GetVenueDropdownItems();
                return View(model);
            }
        }

        // Edit Event - GET
        [HttpGet]
        [Route("Organizer/EditEvent/{eventId:guid}")]
        public IActionResult EditEvent(Guid eventId)
        {
            try
            {
                var organizerId = GetCurrentOrganizerId();
                var eventData = _organizerService.GetEventViewModel(eventId);

                if (eventData == null)
                {
                    TempData["ErrorMessage"] = "Event not found.";
                    return RedirectToAction(nameof(MyEvents));
                }

                if (eventData.OrganizerId != organizerId)
                {
                    TempData["ErrorMessage"] = "You don't have permission to edit this event.";
                    return RedirectToAction(nameof(MyEvents));
                }

                // Convert to EventsViewModel
                var model = new EventsViewModel
                {
                    EventId = eventData.EventId,
                    Title = eventData.Title,
                    Description = eventData.Description,
                    Date = eventData.Date,
                    CategoryId = eventData.CategoryId,
                    CategoryName = eventData.CategoryName,
                    VenueId = eventData.VenueId,
                    VenueName = eventData.VenueName,
                    VenueAddress = eventData.VenueAddress,
                    ImageUrl = eventData.ImageUrl,
                    ExpectedCapacity = eventData.ExpectedCapacity,
                    Status = eventData.Status,
                    OrganizerId = eventData.OrganizerId,
                    Categories = _organizerService.GetCategoryDropdownItems(),
                    Venues = _organizerService.GetVenueDropdownItems()
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading event for editing: {EventId}", eventId);
                TempData["ErrorMessage"] = "Unable to load event for editing.";
                return RedirectToAction(nameof(MyEvents));
            }
        }

        // Edit Event - POST
        [HttpPost]
        [Route("Organizer/EditEvent/{eventId:guid}")]
        [ValidateAntiForgeryToken]
        public IActionResult EditEvent(EventsViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    model.Categories = _organizerService.GetCategoryDropdownItems();
                    model.Venues = _organizerService.GetVenueDropdownItems();
                    return View(model);
                }

                var organizerId = GetCurrentOrganizerId();
                model.OrganizerId = organizerId;

                var result = _organizerService.UpdateEvent(model);

                if (result)
                {
                    TempData["SuccessMessage"] = "Event updated successfully!";
                    return RedirectToAction(nameof(ViewEvent), new { eventId = model.EventId });
                }
                else
                {
                    ModelState.AddModelError("", "Failed to update event. Please try again.");
                    model.Categories = _organizerService.GetCategoryDropdownItems();
                    model.Venues = _organizerService.GetVenueDropdownItems();
                    return View(model);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating event: {EventId}", model.EventId);
                ModelState.AddModelError("", "An error occurred while updating the event.");
                model.Categories = _organizerService.GetCategoryDropdownItems();
                model.Venues = _organizerService.GetVenueDropdownItems();
                return View(model);
            }
        }

        // View Event
        [HttpGet]
        [Route("Organizer/ViewEvent/{eventId:guid}")]
        public IActionResult ViewEvent(Guid eventId)
        {
            try
            {
                var organizerId = GetCurrentOrganizerId();
                var eventData = _organizerService.GetEventViewModel(eventId);

                if (eventData == null)
                {
                    TempData["ErrorMessage"] = "Event not found.";
                    return RedirectToAction(nameof(MyEvents));
                }

                if (eventData.OrganizerId != organizerId)
                {
                    TempData["ErrorMessage"] = "You don't have permission to view this event.";
                    return RedirectToAction(nameof(MyEvents));
                }

                // Convert to EventsViewModel for the view
                var model = new EventsViewModel
                {
                    EventId = eventData.EventId,
                    Title = eventData.Title,
                    Description = eventData.Description,
                    Date = eventData.Date,
                    CategoryId = eventData.CategoryId,
                    CategoryName = eventData.CategoryName,
                    VenueId = eventData.VenueId,
                    VenueName = eventData.VenueName,
                    VenueAddress = eventData.VenueAddress,
                    ImageUrl = eventData.ImageUrl,
                    ExpectedCapacity = eventData.ExpectedCapacity,
                    Status = eventData.Status,
                    OrganizerId = eventData.OrganizerId
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error viewing event: {EventId}", eventId);
                TempData["ErrorMessage"] = "Unable to load event details.";
                return RedirectToAction(nameof(MyEvents));
            }
        }

        // Delete Event
        [HttpDelete]
        [Route("Organizer/DeleteEvent/{eventId:guid}")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteEvent(Guid eventId)
        {
            try
            {
                var organizerId = GetCurrentOrganizerId();
                var eventData = _organizerService.GetEventViewModel(eventId);

                if (eventData == null)
                {
                    return Json(new { success = false, message = "Event not found." });
                }

                if (eventData.OrganizerId != organizerId)
                {
                    return Json(new { success = false, message = "You don't have permission to delete this event." });
                }

                var result = _organizerService.DeleteEvent(eventId);

                if (result)
                {
                    return Json(new { success = true, message = "Event deleted successfully!" });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to delete event. Please try again." });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting event: {EventId}", eventId);
                return Json(new { success = false, message = "An error occurred while deleting the event." });
            }
        }

        // Profile - GET
        [HttpGet]
        [Route("Organizer/Profile")]
        public IActionResult Profile()
        {
            try
            {
                var organizerId = GetCurrentOrganizerId();
                var user = _organizerService.GetOrganizerProfile(organizerId);

                if (user == null)
                {
                    TempData["ErrorMessage"] = "Unable to load profile.";
                    return View(new OrganizerProfileViewModel { UserId = organizerId });
                }

                // Convert User entity to OrganizerProfileViewModel
                var model = new OrganizerProfileViewModel
                {
                    UserId = user.UserId,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    OrganizationName = user.OrganizationName ?? string.Empty,
                    OrganizationDescription = user.OrganizationDescription ?? string.Empty,
                    OrganizationAddress = user.OrganizationAddress ?? string.Empty,
                    OrganizationTelephone = user.OrganizationTelephone ?? string.Empty,
                    JoinedDate = user.CreatedAt
                };

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading organizer profile");
                TempData["ErrorMessage"] = "Unable to load your profile.";
                return View(new OrganizerProfileViewModel());
            }
        }

        // Profile - POST
        [HttpPost]
        [Route("Organizer/Profile")]
        [ValidateAntiForgeryToken]
        public IActionResult Profile(OrganizerProfileViewModel model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var organizerId = GetCurrentOrganizerId();
                model.UserId = organizerId;

                // Get existing user data
                var user = _organizerService.GetOrganizerProfile(organizerId);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "Profile not found.";
                    return View(model);
                }

                // Update user properties
                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Email = model.Email;
                user.PhoneNumber = model.PhoneNumber;
                user.OrganizationName = model.OrganizationName;
                user.OrganizationDescription = model.OrganizationDescription;
                user.OrganizationAddress = model.OrganizationAddress;
                user.OrganizationTelephone = model.OrganizationTelephone;
                
                var result = _organizerService.UpdateOrganizerProfile(user);

                if (result)
                {
                    TempData["SuccessMessage"] = "Profile updated successfully!";
                }
                else
                {
                    TempData["ErrorMessage"] = "Failed to update profile. Please try again.";
                }

                return RedirectToAction(nameof(Profile));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating organizer profile");
                TempData["ErrorMessage"] = "An error occurred while updating your profile.";
                return View(model);
            }
        }

        // Reports Page
        [HttpGet]
        [Route("Organizer/Reports")]
        public IActionResult Reports()
        {
            try
            {
                var organizerId = GetCurrentOrganizerId();
                var model = _organizerService.GetReportViewModel(organizerId);
                return View(model ?? new ReportViewModel { OrganizerId = organizerId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading reports page");
                TempData["ErrorMessage"] = "Unable to load reports page.";
                return RedirectToAction(nameof(Index));
            }
        }

        // Generate Sales Report
        [HttpPost]
        [Route("Organizer/GenerateSalesReport")]
        [ValidateAntiForgeryToken]
        public IActionResult GenerateSalesReport(DateTime? startDate = null, DateTime? endDate = null, Guid? eventId = null)
        {
            try
            {
                var organizerId = GetCurrentOrganizerId();
                var end = endDate ?? DateTime.Now;
                var start = startDate ?? end.AddDays(-30);

                var pdfData = _organizerService.GeneratePdfReport("Sales", organizerId, start, end, eventId);

                if (pdfData != null && pdfData.Length > 0)
                {
                    return File(pdfData, "application/pdf", $"SalesReport_{start:yyyyMMdd}_{end:yyyyMMdd}.pdf");
                }
                else
                {
                    TempData["ErrorMessage"] = "Unable to generate PDF report.";
                    return RedirectToAction(nameof(Reports));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating sales report");
                TempData["ErrorMessage"] = "An error occurred while generating the report.";
                return RedirectToAction(nameof(Reports));
            }
        }

        // Generate Attendee Report
        [HttpPost]
        [Route("Organizer/GenerateAttendeeReport")]
        [ValidateAntiForgeryToken]
        public IActionResult GenerateAttendeeReport(DateTime? startDate = null, DateTime? endDate = null, Guid? eventId = null)
        {
            try
            {
                var organizerId = GetCurrentOrganizerId();
                var end = endDate ?? DateTime.Now;
                var start = startDate ?? end.AddDays(-30);

                var pdfData = _organizerService.GeneratePdfReport("Attendee", organizerId, start, end, eventId);

                if (pdfData != null && pdfData.Length > 0)
                {
                    return File(pdfData, "application/pdf", $"AttendeeReport_{start:yyyyMMdd}_{end:yyyyMMdd}.pdf");
                }
                else
                {
                    TempData["ErrorMessage"] = "Unable to generate PDF report.";
                    return RedirectToAction(nameof(Reports));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating attendee report");
                TempData["ErrorMessage"] = "An error occurred while generating the report.";
                return RedirectToAction(nameof(Reports));
            }
        }

        // AJAX endpoint for getting events by organizer
        [HttpGet]
        [Route("Organizer/GetEvents")]
        public JsonResult GetOrganizerEvents()
        {
            try
            {
                var organizerId = GetCurrentOrganizerId();
                var events = _organizerService.GetEventDropdownItems(organizerId);
                return Json(events ?? new List<EventDropdownItem>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting organizer events");
                return Json(new { error = "Unable to load events" });
            }
        }

        // AJAX endpoint for dashboard refresh
        [HttpGet]
        [Route("Organizer/RefreshDashboard")]
        public JsonResult RefreshDashboard()
        {
            try
            {
                var organizerId = GetCurrentOrganizerId();
                var dashboardData = _organizerService.GetDashboardData(organizerId);
                return Json(new { success = true, data = dashboardData });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error refreshing dashboard");
                return Json(new { success = false, error = "Unable to refresh dashboard" });
            }
        }
    }
}