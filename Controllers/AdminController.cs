using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Models;
using Microsoft.AspNetCore.Mvc;

namespace EventTicketingWebApp.Controllers
{
    public class AdminController : Controller
    {
        private readonly IAdminService _service;
        private readonly ApplicationDbContext _context;
        public AdminController(IAdminService service, ApplicationDbContext context)
        {
            _service = service;
            _context = context;
        }

        public IActionResult Index()
        {
            // Check if user is logged in and is an admin
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Admin.ToString())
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

        public IActionResult Users()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Admin.ToString())
            {
                return RedirectToAction("Login", "Authentication");
            }

            ViewData["Title"] = "Manage Users - ETicketing System";
            return View();
        }

        public IActionResult Events()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Admin.ToString())
            {
                return RedirectToAction("Login", "Authentication");
            }

            ViewData["Title"] = "Manage Events - ETicketing System";
            return View();
        }

        public IActionResult Reports()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");

            if (string.IsNullOrEmpty(userId) || userRole != UserRole.Admin.ToString())
            {
                return RedirectToAction("Login", "Authentication");
            }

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
