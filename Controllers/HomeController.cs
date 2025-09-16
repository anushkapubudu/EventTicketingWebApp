using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Models;
using EventTicketingWebApp.Seeders;
using Humanizer.Localisation;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EventTicketingWebApp.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IEventService _eventService;
    private readonly EventSeeder _eventSeeder;

    public HomeController(ILogger<HomeController> logger, IEventService eventService, EventSeeder eventSeeder
        )
    {
        _logger = logger;
        _eventService = eventService;
        _eventSeeder = eventSeeder;
    }

    //public IActionResult Index()
    //{
    //    return View();
    //}

    public async Task<IActionResult> Index(string? search, string? venue, DateTime? date, string? category)
    {
        // If no filters, fetch all published events
        if (string.IsNullOrEmpty(search) && string.IsNullOrEmpty(venue) && !date.HasValue && string.IsNullOrEmpty(category))
        {
            var events = await _eventService.GetAllEventsAsync();
            _logger.LogInformation($"HomeController.Index: Fetched {events.Count} published events (no filters)");
            return View(events);
        }

        // Fetch filtered events
        var filteredEvents = await _eventService.SearchEventsAsync(venue, date, category, null);
        _logger.LogInformation($"HomeController.Index: Fetched {filteredEvents.Count} filtered events for venue: {venue}, date: {date}, category: {category}");
        return View(filteredEvents);
    }

    public IActionResult Privacy()
    {
        return View();
    }
    [HttpGet]
    public async Task<IActionResult> SeedData()
    {
        await _eventSeeder.SeedDataAsync();
        return RedirectToAction("Index");
    }

    public async Task<IActionResult> EventDetail(Guid id)
    {
        var ev = await _eventService.GetEventByIdAsync(id);
        if (ev == null)
        {
            return NotFound();
        }

        // Map the Event entity to your EventDetailViewModel
        var model = new EventDetailViewModel
        {
            Id = ev.EventId,
            Title = ev.Title,
            Category = ev.Category?.Name ?? "",
            ImageUrl = ev.EventBanner ?? "",
            Date = ev.Date,
            Time = ev.Date.ToString("hh:mm tt"),
            Location = ev.Venue?.Address ?? "",
            Venue = ev.Venue?.Name ?? "",
            Description = ev.Description ?? "",
            NormalPrice = ev.TicketTypes?.OrderBy(t => t.Price).FirstOrDefault()?.Price ?? 0,
            VipPrice = ev.TicketTypes?.OrderByDescending(t => t.Price).FirstOrDefault()?.Price ?? 0,
            OrganizerName = (ev.Organizer?.OrganizationName ?? $"{ev.Organizer?.FirstName} {ev.Organizer?.LastName}".Trim()) ?? "",
            OrganizerDescription = ev.Organizer?.OrganizationDescription ?? "",
            OrganizerEmail = ev.Organizer?.Email ?? "",
            OrganizerPhone = ev.Organizer?.PhoneNumber ?? "",
            OrganizerWebsite = "" // Only map if you have this property
        };
         return View("Event-Detail", model);
    }


    //{
    //    // Mock data for demonstration purposes
    //    var eventsData = new List<EventDetailViewModel>
    //    {
    //        new EventDetailViewModel
    //        {
    //            Id = 1,
    //            Title = "Rock Concert 2024",
    //            Category = "Concert",
    //            ImageUrl = "/images/rock-concert.jpg",
    //            Date = new DateTime(2024, 12, 15),
    //            Time = "8:00 PM",
    //            Location = "New York, NY",
    //            Venue = "Madison Square Garden",
    //            Description = "Experience an electrifying night of rock music with legendary bands and emerging artists. Get ready to headbang!",
    //            NormalPrice = 75.00m,
    //            VipPrice = 150.00m,
    //            OrganizerName = "Music Events Pro",
    //            OrganizerDescription = "Leading concert promoter with 15+ years of experience organizing major music events.",
    //            OrganizerEmail = "info@musiceventspro.com",
    //            OrganizerPhone = "+1 (555) 234-5678",
    //            OrganizerWebsite = "www.musiceventspro.com"
    //        },
    //        new EventDetailViewModel
    //        {
    //            Id = 2,
    //            Title = "Classical Symphony Night",
    //            Category = "Classical",
    //            ImageUrl = "/images/classical-symphony.jpg",
    //            Date = new DateTime(2024, 12, 22),
    //            Time = "7:30 PM",
    //            Location = "New York, NY",
    //            Venue = "Carnegie Hall",
    //            Description = "An evening of timeless classical masterpieces performed by the renowned City Symphony Orchestra. A treat for the senses.",
    //            NormalPrice = 60.00m,
    //            VipPrice = 120.00m,
    //            OrganizerName = "Theater Productions Inc.",
    //            OrganizerDescription = "Professional theater company specializing in classical and contemporary performances.",
    //            OrganizerEmail = "contact@theaterproductions.com",
    //            OrganizerPhone = "+1 (555) 345-6789",
    //            OrganizerWebsite = "www.theaterproductions.com"
    //        },
    //        new EventDetailViewModel
    //        {
    //            Id = 3,
    //            Title = "Jazz Night Live",
    //            Category = "Jazz",
    //            ImageUrl = "/images/jazz-night.jpg",
    //            Date = new DateTime(2024, 11, 28),
    //            Time = "9:00 PM",
    //            Location = "New York, NY",
    //            Venue = "Blue Note Club",
    //            Description = "Immerse yourself in the soulful rhythms of live jazz. Featuring top local and international jazz artists.",
    //            NormalPrice = 50.00m,
    //            VipPrice = 100.00m,
    //            OrganizerName = "Cultural Events Management",
    //            OrganizerDescription = "Dedicated to bringing diverse cultural experiences to our community.",
    //            OrganizerEmail = "hello@culturalevents.com",
    //            OrganizerPhone = "+1 (555) 456-7890",
    //            OrganizerWebsite = "www.culturalevents.com"
    //        }


    //    var eventDetail = eventsData.FirstOrDefault(e => e.Id == id);

    //    if (eventDetail == null)
    //    {
    //        return NotFound(); // Or redirect to an error page
    //    }

    //    return View("Event-Detail", eventDetail);
    //}


    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
