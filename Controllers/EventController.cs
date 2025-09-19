using Microsoft.AspNetCore.Mvc;
using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Models;

namespace EventTicketingWebApp.Controllers
{
    [Route("Event")]
    public class EventController : Controller
    {
        private readonly IEventService _eventService;
        private readonly ILogger<EventController> _logger;

        public EventController(IEventService eventService, ILogger<EventController> logger)
        {
            _eventService = eventService;
            _logger = logger;
        }

        // GET: Event/Index
        [HttpGet]
        [Route("Index")]
        public async Task<IActionResult> Index()
        {
            try
            {
                if (!IsAdmin()) return RedirectToAction("Login", "Authentication");

                var events = await _eventService.GetAllEventsAsync();
                return View(events);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving events for admin");
                TempData["ErrorMessage"] = "An error occurred while retrieving events. Please try again.";
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: Event/Details/{id}
        [HttpGet]
        [Route("Details/{id}")]
        public async Task<IActionResult> Details(Guid id)
        {
            try
            {
                if (!IsAdmin()) return RedirectToAction("Login", "Authentication");

                var evt = await _eventService.GetEventByIdAsync(id);

                if (evt == null)
            {
                return NotFound();
            }

                return View(evt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving event details for ID: {EventId}", id);
                TempData["ErrorMessage"] = "An error occurred while retrieving event details. Please try again.";
                return RedirectToAction("Index");
            }
        }

        // GET: Event/Create
        [HttpGet]
        [Route("Create")]
        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Authentication");
            return View();
        }

        // POST: Event/Create
        [HttpPost]
        [Route("Create")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event evt)
        {
            try
            {
                if (!IsAdmin()) return RedirectToAction("Login", "Authentication");

                if (ModelState.IsValid)
                {
                    evt.EventId = Guid.NewGuid(); // Ensure Guid is generated
                    await _eventService.AddEventAsync(evt);
                    TempData["SuccessMessage"] = "Event created successfully.";
                    return RedirectToAction(nameof(Index));
                }
                return View(evt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating event");
                TempData["ErrorMessage"] = "An error occurred while creating the event. Please try again.";
                return View(evt);
            }
        }

        // GET: Event/Edit/{id}
        [HttpGet]
        [Route("Edit/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            try
            {
                if (!IsAdmin()) return RedirectToAction("Login", "Authentication");

                var evt = await _eventService.GetEventByIdAsync(id);
                if (evt == null)
                {
                    return NotFound();
                }
                return View(evt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving event for edit, ID: {EventId}", id);
                TempData["ErrorMessage"] = "An error occurred while retrieving the event. Please try again.";
                return RedirectToAction("Index");
            }
        }

        // POST: Event/Edit/{id}
        [HttpPost]
        [Route("Edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Event evt)
        {
            try
            {
                if (!IsAdmin()) return RedirectToAction("Login", "Authentication");

                if (id != evt.EventId)
                {
                    return BadRequest();
                }

                if (ModelState.IsValid)
                {
                    await _eventService.UpdateEventAsync(evt);
                    TempData["SuccessMessage"] = "Event updated successfully.";
                    return RedirectToAction(nameof(Index));
                }
                return View(evt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating event, ID: {EventId}", id);
                TempData["ErrorMessage"] = "An error occurred while updating the event. Please try again.";
                return View(evt);
            }
        }

        // GET: Event/Delete/{id}
        [HttpGet]
        [Route("Delete/{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                if (!IsAdmin()) return RedirectToAction("Login", "Authentication");

                var evt = await _eventService.GetEventByIdAsync(id);

                if (evt == null)
                {
                    return NotFound();
                }

                return View(evt);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving event for deletion, ID: {EventId}", id);
                TempData["ErrorMessage"] = "An error occurred while retrieving the event. Please try again.";
                return RedirectToAction("Index");
            }
        }

        // POST: Event/DeleteConfirmed/{id}
        [HttpPost, ActionName("Delete")]
        [Route("Delete/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            try
            {
                if (!IsAdmin()) return RedirectToAction("Login", "Authentication");

                var result = await _eventService.DeleteEventAsync(id);
                if (result)
                {
                    TempData["SuccessMessage"] = "Event deleted successfully.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Event not found or could not be deleted.";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting event, ID: {EventId}", id);
                TempData["ErrorMessage"] = "An error occurred while deleting the event. Please try again.";
                return RedirectToAction("Index");
            }
        }


        private bool IsAdmin()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");
            return !string.IsNullOrEmpty(userId) && userRole == UserRole.Admin.ToString();
        }
    }
}
