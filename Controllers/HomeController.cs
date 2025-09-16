using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Helpers;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EventTicketingWebApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        // Get featured events for the home page
        var featuredEvents = await _context.Events
            .Include(e => e.Organizer)
            .Include(e => e.Category)
            .Include(e => e.Venue)
            .Include(e => e.TicketTypes)
            .Where(e => e.Status == EventStatus.Published)
            .OrderBy(e => e.Date)
            .Take(3)
            .ToListAsync();

        var eventViewModels = featuredEvents.Select(e => new EventDetailViewModel
        {
            Id = 1, // For compatibility
            Title = e.Title,
            Description = e.Description ?? "",
            ImageUrl = e.EventBanner ?? "https://via.placeholder.com/400x300",
            Category = e.Category.Name,
            Date = e.Date,
            Time = e.Date.ToString("h:mm tt"),
            Location = e.Venue.Address,
            Venue = e.Venue.Name,
            NormalPrice = e.TicketTypes.FirstOrDefault(tt => tt.Name == "Normal")?.Price ?? 0,
            VipPrice = e.TicketTypes.FirstOrDefault(tt => tt.Name == "VIP")?.Price ?? 0,
            OrganizerName = e.Organizer.OrganizationName ?? $"{e.Organizer.FirstName} {e.Organizer.LastName}",
            OrganizerDescription = e.Organizer.OrganizationDescription ?? "",
            OrganizerEmail = e.Organizer.Email,
            OrganizerPhone = e.Organizer.PhoneNumber ?? "",
            OrganizerWebsite = e.Organizer.OrganizationName?.ToLower().Replace(" ", "") + ".com"
        }).ToList();

        ViewBag.FeaturedEvents = eventViewModels;
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    public async Task<IActionResult> EventDetail(int id)
    {
        // Get the first real event from database for checkout IDs
        var eventEntity = await _context.Events
            .Include(e => e.Organizer)
            .Include(e => e.Category)
            .Include(e => e.Venue)
            .Include(e => e.TicketTypes)
            .FirstOrDefaultAsync(e => e.Status == EventStatus.Published);
        
        if (eventEntity == null)
        {
            return NotFound();
        }

        // Use mock data for display but pass real IDs for checkout
        var viewModel = new EventDetailViewModel
        {
            Id = 1,
            Title = "Rock Concert 2024",
            Description = "Experience the ultimate rock concert featuring top artists from around the world. This electrifying event promises an unforgettable night of music, energy, and pure entertainment.",
            ImageUrl = "https://images.unsplash.com/photo-1470229722913-7c0e2dbbafd3?ixlib=rb-4.0.3&ixid=M3wxMjA3fDB8MHxwaG90by1wYWdlfHx8fGVufDB8fHx8fA%3D%3D&auto=format&fit=crop&w=2070&q=80",
            Category = "Concert",
            Date = DateTime.Now.AddDays(30),
            Time = "8:00 PM",
            Location = "New York, NY",
            Venue = "Madison Square Garden",
            NormalPrice = 75.00m,
            VipPrice = 150.00m,
            OrganizerName = "Music Events Pro",
            OrganizerDescription = "Leading concert promoter with 15+ years of experience organizing major music events.",
            OrganizerEmail = "info@musiceventspro.com",
            OrganizerPhone = "+1 (555) 234-5678",
            OrganizerWebsite = "www.musiceventspro.com"
        };

        // Pass real database IDs for checkout functionality
        ViewBag.EventId = eventEntity.EventId;
        ViewBag.NormalTicketTypeId = eventEntity.TicketTypes.FirstOrDefault(tt => tt.Name == "Normal")?.TicketTypeId;
        ViewBag.VipTicketTypeId = eventEntity.TicketTypes.FirstOrDefault(tt => tt.Name == "VIP")?.TicketTypeId;
        
        return View("Event-Detail", viewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
