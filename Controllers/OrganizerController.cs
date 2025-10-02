using Microsoft.AspNetCore.Mvc;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Models.ViewModels;
using EventTicketingWebApp.Data;
using Microsoft.EntityFrameworkCore;

namespace EventTicketingWebApp.Controllers
{
    public class OrganizerController : Controller
    {
        private readonly IOrganizerService _organizerService;
        private readonly IEventService _eventService;
        private readonly ApplicationDbContext _context;

        public OrganizerController(IOrganizerService organizerService, IEventService eventService, ApplicationDbContext context)
        {
            _organizerService = organizerService;
            _eventService = eventService;
            _context = context;
        }

        private bool IsOrganizerAuthenticated()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");
            return !string.IsNullOrEmpty(userId) && userRole == UserRole.Organizer.ToString();
        }

        private Guid GetCurrentUserId()
        {
            var userId = HttpContext.Session.GetString("UserId");
            return Guid.Parse(userId!);
        }

        [Route("Organizer")]
        [Route("Organizer/Index")]
        public async Task<IActionResult> Index()
        {
            if (!IsOrganizerAuthenticated())
            {
                return RedirectToAction("Login", "Authentication");
            }

            var organizerId = GetCurrentUserId();
            var dashboardStats = await _organizerService.GetDashboardStatsAsync(organizerId);

            ViewData["Title"] = "Organizer Dashboard - ETicketing System";
            return View(dashboardStats);
        }


        [Route("Organizer/CreateEvent")]
        public async Task<IActionResult> CreateEvent()
        {
            if (!IsOrganizerAuthenticated())
            {
                return RedirectToAction("Login", "Authentication");
            }

            var viewModel = new CreateEventViewModel
            {
                Date = DateTime.Now.AddDays(1), // Default to tomorrow
                Status = EventStatus.Published, // Default to Published
                Categories = await _context.EventCategories.ToListAsync(),
                Venues = await _context.EventVenues.ToListAsync(),
                TicketTypes = new List<TicketTypeViewModel>
                {
                    new TicketTypeViewModel()
                }
            };

            ViewData["Title"] = "Create Event - ETicketing System";
            return View(viewModel);
        }

        [HttpPost]
        [Route("Organizer/CreateEvent")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateEvent(CreateEventViewModel model)
        {
            if (!IsOrganizerAuthenticated())
            {
                return RedirectToAction("Login", "Authentication");
            }

            if (!ModelState.IsValid)
            {
                model.Categories = await _context.EventCategories.ToListAsync();
                model.Venues = await _context.EventVenues.ToListAsync();
                return View(model);
            }

            var organizerId = GetCurrentUserId();
            var eventEntity = new Event
            {
                EventId = Guid.NewGuid(),
                Title = model.Title,
                Description = model.Description,
                Date = model.Date,
                OrganizerId = organizerId,
                CategoryId = model.CategoryId,
                VenueId = model.VenueId,
                Status = EventStatus.Published, // Always set to Published when creating
                EventBanner = model.EventBanner,
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow
            };

            var ticketTypes = model.TicketTypes.Select(tt => new TicketType
            {
                TicketTypeId = Guid.NewGuid(),
                EventId = eventEntity.EventId,
                Name = tt.Name,
                Description = string.Empty, // Default empty description
                Price = tt.Price,
                AvailableQuantity = tt.AvailableQuantity,
                TotalQuantity = tt.AvailableQuantity,
                SaleStartDate = DateTime.Now.AddDays(-30), // Default: 30 days ago
                SaleEndDate = eventEntity.Date.AddDays(-1), // Default: 1 day before event
                CreatedAt = DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow
            }).ToList();

            var success = await _organizerService.CreateEventWithTicketTypesAsync(eventEntity, ticketTypes);

            if (success)
            {
                TempData["SuccessMessage"] = "Event created successfully!";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Failed to create event. Please try again.");
            model.Categories = await _context.EventCategories.ToListAsync();
            model.Venues = await _context.EventVenues.ToListAsync();
            return View(model);
        }

        [Route("Organizer/EditEvent/{id}")]
        public async Task<IActionResult> EditEvent(Guid id)
        {
            if (!IsOrganizerAuthenticated())
            {
                return RedirectToAction("Login", "Authentication");
            }

            var organizerId = GetCurrentUserId();
            var eventEntity = await _eventService.GetEventByIdAsync(id);

            if (eventEntity == null || eventEntity.OrganizerId != organizerId)
            {
                return NotFound();
            }

            var viewModel = new EditEventViewModel
            {
                EventId = eventEntity.EventId,
                Title = eventEntity.Title,
                Description = eventEntity.Description,
                Date = eventEntity.Date,
                CategoryId = eventEntity.CategoryId,
                VenueId = eventEntity.VenueId,
                Status = eventEntity.Status,
                EventBanner = eventEntity.EventBanner,
                Categories = await _context.EventCategories.ToListAsync(),
                Venues = await _context.EventVenues.ToListAsync(),
                TicketTypes = eventEntity.TicketTypes.Select(tt => new EditTicketTypeViewModel
                {
                    TicketTypeId = tt.TicketTypeId,
                    Name = tt.Name,
                    Price = tt.Price,
                    AvailableQuantity = tt.AvailableQuantity
                }).ToList()
            };

            ViewData["Title"] = "Edit Event - ETicketing System";
            return View(viewModel);
        }

        [HttpPost]
        [Route("Organizer/EditEvent")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditEvent(EditEventViewModel model)
        {
            if (!IsOrganizerAuthenticated())
            {
                return RedirectToAction("Login", "Authentication");
            }

            if (!ModelState.IsValid)
            {
                model.Categories = await _context.EventCategories.ToListAsync();
                model.Venues = await _context.EventVenues.ToListAsync();
                return View(model);
            }

            var organizerId = GetCurrentUserId();
            var eventEntity = await _eventService.GetEventByIdAsync(model.EventId);

            if (eventEntity == null || eventEntity.OrganizerId != organizerId)
            {
                return NotFound();
            }

            eventEntity.Title = model.Title;
            eventEntity.Description = model.Description;
            eventEntity.Date = model.Date;
            eventEntity.CategoryId = model.CategoryId;
            eventEntity.VenueId = model.VenueId;
            eventEntity.Status = model.Status;
            eventEntity.EventBanner = model.EventBanner;
            eventEntity.ModifiedAt = DateTime.UtcNow;

            var ticketTypes = model.TicketTypes.Select(tt => new TicketType
            {
                TicketTypeId = tt.TicketTypeId ?? Guid.NewGuid(),
                EventId = eventEntity.EventId,
                Name = tt.Name,
                Description = string.Empty, // Default empty description
                Price = tt.Price,
                AvailableQuantity = tt.AvailableQuantity,
                TotalQuantity = tt.AvailableQuantity,
                SaleStartDate = DateTime.Now.AddDays(-30), // Default: 30 days ago
                SaleEndDate = eventEntity.Date.AddDays(-1), // Default: 1 day before event
                CreatedAt = tt.TicketTypeId.HasValue ? DateTime.UtcNow : DateTime.UtcNow,
                ModifiedAt = DateTime.UtcNow
            }).ToList();

            var success = await _organizerService.UpdateEventWithTicketTypesAsync(eventEntity, ticketTypes);

            if (success)
            {
                TempData["SuccessMessage"] = "Event updated successfully!";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Failed to update event. Please try again.");
            model.Categories = await _context.EventCategories.ToListAsync();
            model.Venues = await _context.EventVenues.ToListAsync();
            return View(model);
        }

        [HttpPost]
        [Route("Organizer/DeleteEvent/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteEvent(Guid id)
        {
            if (!IsOrganizerAuthenticated())
            {
                return RedirectToAction("Login", "Authentication");
            }

            var organizerId = GetCurrentUserId();
            var success = await _organizerService.DeleteEventAsync(id, organizerId);

            if (success)
            {
                TempData["SuccessMessage"] = "Event deleted successfully!";
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to delete event or event not found.";
            }

            return RedirectToAction("Index");
        }

        [Route("Organizer/Profile")]
        public async Task<IActionResult> Profile()
        {
            if (!IsOrganizerAuthenticated())
            {
                return RedirectToAction("Login", "Authentication");
            }

            var organizerId = GetCurrentUserId();
            var organizer = await _organizerService.GetOrganizerProfileAsync(organizerId);

            if (organizer == null)
            {
                return NotFound();
            }

            var viewModel = new OrganizerProfileViewModel
            {
                UserId = organizer.UserId,
                Username = organizer.Username,
                Email = organizer.Email,
                FirstName = organizer.FirstName,
                LastName = organizer.LastName,
                PhoneNumber = organizer.PhoneNumber,
                OrganizationName = organizer.OrganizationName,
                OrganizationTelephone = organizer.OrganizationTelephone,
                OrganizationAddress = organizer.OrganizationAddress,
                OrganizationDescription = organizer.OrganizationDescription,
                Role = organizer.Role,
                IsActive = organizer.IsActive
            };

            ViewData["Title"] = "Organizer Profile - ETicketing System";
            return View(viewModel);
        }

        [HttpPost]
        [Route("Organizer/Profile")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(OrganizerProfileViewModel model)
        {
            if (!IsOrganizerAuthenticated())
            {
                return RedirectToAction("Login", "Authentication");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var organizerId = GetCurrentUserId();
            var organizer = await _organizerService.GetOrganizerProfileAsync(organizerId);

            if (organizer == null)
            {
                return NotFound();
            }

            organizer.Username = model.Username;
            organizer.Email = model.Email;
            organizer.FirstName = model.FirstName;
            organizer.LastName = model.LastName;
            organizer.PhoneNumber = model.PhoneNumber;
            organizer.OrganizationName = model.OrganizationName;
            organizer.OrganizationTelephone = model.OrganizationTelephone;
            organizer.OrganizationAddress = model.OrganizationAddress;
            organizer.OrganizationDescription = model.OrganizationDescription;
            organizer.ModifiedAt = DateTime.UtcNow;

            var success = await _organizerService.UpdateOrganizerProfileAsync(organizer);

            if (success)
            {
                TempData["SuccessMessage"] = "Profile updated successfully!";
            }
            else
            {
                ModelState.AddModelError("", "Failed to update profile. Please try again.");
            }

            return View(model);
        }


        [HttpPost]
        [Route("Organizer/GenerateSalesReport")]
        public async Task<IActionResult> GenerateSalesReport(DateTime startDate, DateTime endDate)
        {
            if (!IsOrganizerAuthenticated())
            {
                return RedirectToAction("Login", "Authentication");
            }

            var organizerId = GetCurrentUserId();
            var report = await _organizerService.GenerateSalesReportAsync(organizerId, startDate, endDate);

            ViewData["Title"] = "Sales Report - ETicketing System";
            return View("SalesReport", report);
        }

        [HttpPost]
        [Route("Organizer/GenerateRevenueReport")]
        public async Task<IActionResult> GenerateRevenueReport(DateTime startDate, DateTime endDate)
        {
            if (!IsOrganizerAuthenticated())
            {
                return RedirectToAction("Login", "Authentication");
            }

            var organizerId = GetCurrentUserId();
            var report = await _organizerService.GenerateRevenueReportAsync(organizerId, startDate, endDate);

            ViewData["Title"] = "Revenue Report - ETicketing System";
            return View("RevenueReport", report);
        }

        // Download Sales Report as PDF
        [HttpPost]
        [Route("Organizer/DownloadSalesReportPdf")]
        public async Task<IActionResult> DownloadSalesReportPdf(DateTime startDate, DateTime endDate)
        {
            if (!IsOrganizerAuthenticated())
                return RedirectToAction("Login", "Authentication");

            var organizerId = GetCurrentUserId();
            var report = await _organizerService.GenerateSalesReportAsync(organizerId, startDate, endDate);

            var pdfBytes = (_organizerService as Business.Services.OrganizerService)?.GenerateSalesReportPdf(report);
            return File(pdfBytes, "application/pdf", $"SalesReport_{DateTime.Now:yyyyMMdd}.pdf");
        }

        // Download Revenue Report as PDF
        [HttpPost]
        [Route("Organizer/DownloadRevenueReportPdf")]
        public async Task<IActionResult> DownloadRevenueReportPdf(DateTime startDate, DateTime endDate)
        {
            if (!IsOrganizerAuthenticated())
                return RedirectToAction("Login", "Authentication");

            var organizerId = GetCurrentUserId();
            var report = await _organizerService.GenerateRevenueReportAsync(organizerId, startDate, endDate);

            var pdfBytes = (_organizerService as Business.Services.OrganizerService)?.GenerateRevenueReportPdf(report);
            return File(pdfBytes, "application/pdf", $"RevenueReport_{DateTime.Now:yyyyMMdd}.pdf");
        }
    }
}
