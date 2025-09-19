using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventTicketingWebApp.Controllers
{
    [Route("Admin")]
    public class AdminController : Controller
    {
        private readonly IEventService _eventService;
        private readonly IAdminService _service;
        private readonly ILogger<AdminController> _logger;

        public AdminController(IEventService eventService, IAdminService service, ILogger<AdminController> logger)
        {
            _eventService = eventService;
            _service = service;
            _logger = logger;
        }

        private bool IsAdmin()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");
            return !(string.IsNullOrEmpty(userId) || userRole != UserRole.Admin.ToString());
        }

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

        public async Task<IActionResult> Events()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            try
            {
                var events = await _eventService.GetAllEventsAsync();
                ViewData["Title"] = "Manage Events - ETicketing System";
                return View(events);
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error loading events: {ex.Message}");
                TempData["ErrorMessage"] = "Failed to load events.";
                return View(new List<object>()); // Return empty list if failed
            }
        }


        public IActionResult Users()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            ViewData["Title"] = "Manage Users - ETicketing System";
            return View(); // Later: call IUserService
        }

        public IActionResult Reports()
        {
            if (!IsAdmin())
                return RedirectToAction("Login", "Authentication");

            ViewData["Title"] = "Reports - ETicketing System";
            return View();
        }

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
    }
}
