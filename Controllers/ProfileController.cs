using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Models;
using Microsoft.AspNetCore.Identity;

namespace EventTicketingWebApp.Controllers
{
    [Route("Profile")]
    public class ProfileController : Controller
    {

        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager; // ✅ Added this

        public ProfileController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager; // ✅ assign it here
        }

        // GET: ProfileViewModel
        public async Task<IActionResult> Index()
        {
            // Get currently logged-in user
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return RedirectToAction("Login", "Account");

            // Map user details to ProfileViewModel
            var model = new ProfileViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Address = $"{user.AddressLine1} {user.AddressLine2}, {user.City}, {user.State} {user.PostalCode}",
                LoyaltyPoints = user.LoyaltyPoints.ToString()
            };

            return View(model);
        }

        // GET: ProfileViewModel/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var profileViewModel = await _context.ProfileViewModel
                .FirstOrDefaultAsync(m => m.Id == id);
            if (profileViewModel == null)
            {
                return NotFound();
            }

            return View(profileViewModel);
        }

        // GET: ProfileViewModel/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ProfileViewModel/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,FirstName,LastName,Email,PhoneNumber,Address,LoyaltyPoints")] ProfileViewModel profileViewModel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(profileViewModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(profileViewModel);
        }

        // GET: ProfileViewModel/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var profileViewModel = await _context.ProfileViewModel.FindAsync(id);
            if (profileViewModel == null)
            {
                return NotFound();
            }
            return View(profileViewModel);
        }

        // POST: ProfileViewModel/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,FirstName,LastName,Email,PhoneNumber,Address,LoyaltyPoints")] ProfileViewModel profileViewModel)
        {
            if (id != profileViewModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(profileViewModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ProfileViewModelExists(profileViewModel.Id))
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
            return View(profileViewModel);
        }

        // GET: ProfileViewModel/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var profileViewModel = await _context.ProfileViewModel
                .FirstOrDefaultAsync(m => m.Id == id);
            if (profileViewModel == null)
            {
                return NotFound();
            }

            return View(profileViewModel);
        }

        // POST: ProfileViewModel/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var profileViewModel = await _context.ProfileViewModel.FindAsync(id);
            if (profileViewModel != null)
            {
                _context.ProfileViewModel.Remove(profileViewModel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ProfileViewModelExists(string id)
        {
            return _context.ProfileViewModel.Any(e => e.Id == id);
        }
    }
}
