using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Data;
using Microsoft.EntityFrameworkCore;
using EventTicketingWebApp.Models;

namespace EventTicketingWebApp.Controllers
{
    public class AdminEventController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminEventController> _logger;

        public AdminEventController(ApplicationDbContext context, ILogger<AdminEventController> logger)
        {
            _context = context;
            _logger = logger;
            _context = context;
        }

        // GET: AdminEvent/Index
        public async Task<IActionResult> Index()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Authentication");

            var events = await _context.Events
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .ToListAsync();

            return View(events);
        }

        // GET: AdminEvent/Details/{id}
        public async Task<IActionResult> Details(Guid id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Authentication");

            var evt = await _context.Events
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(e => e.EventId == id);
            
            if (evt == null)
            {
                return NotFound();
            }

            return View(evt);
        }

        // GET: AdminEvent/Create
        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Authentication");
            return View();
        }

        // POST: AdminEvent/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Event evt)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Authentication");

            if (ModelState.IsValid)
            {
                evt.EventId = Guid.NewGuid(); // Ensure Guid is generated
                _context.Add(evt);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(evt);
        }

        // GET: AdminEvent/Edit/{id}
        public async Task<IActionResult> Edit(Guid id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Authentication");

            var evt = await _context.Events.FindAsync(id);
            if (evt == null)
            {
                return NotFound();
            }
            return View(evt);
        }

        // POST: AdminEvent/Edit/{id}
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Guid id, Event evt)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Authentication");

            if (id != evt.EventId)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(evt);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(evt);
        }

        // GET: AdminEvent/Delete/{id}
        public async Task<IActionResult> Delete(Guid id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Authentication");

            var evt = await _context.Events
                .Include(e => e.Category)
                .Include(e => e.Venue)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (evt == null)
            {
                return NotFound();
            }

            return View(evt);
        }

        // POST: AdminEvent/DeleteConfirmed/{id}
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            if (!IsAdmin()) return RedirectToAction("Login", "Authentication");

            var evt = await _context.Events.FindAsync(id);
            if (evt != null)
            {
                _context.Events.Remove(evt);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EventExists(Guid id)
        {
            return _context.Events.Any(e => e.EventId == id);
        }

        private bool IsAdmin()
        {
            var userId = HttpContext.Session.GetString("UserId");
            var userRole = HttpContext.Session.GetString("UserRole");
            return !string.IsNullOrEmpty(userId) && userRole == UserRole.Admin.ToString();
        }
    }
}
