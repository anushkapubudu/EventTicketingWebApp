using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Business.Services;
using EventTicketingWebApp.Data.Entities;
using EventTicketingWebApp.Models;
using Humanizer.Localisation;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace EventTicketingWebApp.Controllers;

[Route("")]
[Route("Home")]
public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IEventService _eventService;
    private readonly DataSeedingService _dataSeedingService;

    public HomeController(ILogger<HomeController> logger, IEventService eventService, DataSeedingService dataSeedingService)
    {
        _logger = logger;
        _eventService = eventService;
        _dataSeedingService = dataSeedingService;
    }

    //public IActionResult Index()
    //{
    //    return View();
    //}

    [HttpGet]
    [Route("")]
    [Route("Index")]
    public async Task<IActionResult> Index(string? search, string? venue, DateTime? date, string? category, string[]? priceRange)
    {
        // Get all events for filter options
        var allEvents = await _eventService.GetAllEventsAsync();
        
        // Filter to only show today's and upcoming events (hide past events from customers)
        var today = DateTime.Today;
        var currentAndUpcomingEvents = allEvents.Where(e => e.Date.Date >= today).ToList();
        
        // Get unique categories and venues for filters (from current and upcoming events only)
        var categories = currentAndUpcomingEvents
            .Where(e => e.Category != null)
            .Select(e => e.Category.Name)
            .Distinct()
            .OrderBy(c => c)
            .ToList();
            
        var venues = currentAndUpcomingEvents
            .Where(e => e.Venue != null)
            .Select(e => e.Venue.Name)
            .Distinct()
            .OrderBy(v => v)
            .ToList();

        // Pass filter data to view
        ViewBag.Categories = categories;
        ViewBag.Venues = venues;
        
        // Pass current filter values to maintain state
        ViewBag.CurrentSearch = search;
        ViewBag.CurrentVenue = venue;
        ViewBag.CurrentDate = date;
        ViewBag.CurrentCategory = category;
        ViewBag.CurrentPriceRange = priceRange ?? new string[0];
        
        // Determine if any filters are active
        bool hasFilters = !string.IsNullOrEmpty(search) || 
                         !string.IsNullOrEmpty(venue) || 
                         date.HasValue || 
                         !string.IsNullOrEmpty(category) || 
                         (priceRange != null && priceRange.Any());
        ViewBag.HasFilters = hasFilters;

        // If no filters, return current and upcoming events only
        if (string.IsNullOrEmpty(search) && string.IsNullOrEmpty(venue) && !date.HasValue && string.IsNullOrEmpty(category) && (priceRange == null || !priceRange.Any()))
        {
            return View(currentAndUpcomingEvents);
        }

        // Fetch filtered events (this will also be filtered by the service to current/upcoming)
        var priceRangeList = priceRange?.ToList();
        var filteredEvents = await _eventService.SearchEventsAsync(search, venue, date, category, priceRangeList);
        
        // Additional filter to ensure we only show current and upcoming events even after search
        var filteredCurrentAndUpcoming = filteredEvents.Where(e => e.Date.Date >= today).ToList();
        return View(filteredCurrentAndUpcoming);
    }

    [Route("Privacy")]
    public IActionResult Privacy()
    {
        return View();
    }
    [HttpGet]
    [Route("SeedData")]
    public async Task<IActionResult> SeedData()
    {
        await _dataSeedingService.SeedDataAsync();
        return RedirectToAction("Index");
    }

    [HttpGet]
    [Route("EventDetail/{id}")]
    public async Task<IActionResult> EventDetail(Guid id)
    {
        var ev = await _eventService.GetEventByIdAsync(id);
        if (ev == null)
        {
            return NotFound();
        }

        // Set ViewBag values for JavaScript
        ViewBag.EventId = ev.EventId;
        ViewBag.NormalTicketTypeId = ev.TicketTypes?.OrderBy(t => t.Price).FirstOrDefault()?.TicketTypeId;
        ViewBag.VipTicketTypeId = ev.TicketTypes?.OrderByDescending(t => t.Price).FirstOrDefault()?.TicketTypeId;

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
            TicketTypes = ev.TicketTypes?.ToList() ?? new List<TicketType>(),
            NormalPrice = ev.TicketTypes?.OrderBy(t => t.Price).FirstOrDefault()?.Price ?? 0,
            VipPrice = ev.TicketTypes?.OrderByDescending(t => t.Price).FirstOrDefault()?.Price ?? 0,
            OrganizerName = !string.IsNullOrEmpty(ev.Organizer?.OrganizationName) 
                ? ev.Organizer.OrganizationName 
                : (!string.IsNullOrEmpty(ev.Organizer?.FirstName) || !string.IsNullOrEmpty(ev.Organizer?.LastName))
                    ? $"{ev.Organizer?.FirstName} {ev.Organizer?.LastName}".Trim()
                    : "Event Organizer",
            OrganizerDescription = !string.IsNullOrEmpty(ev.Organizer?.OrganizationDescription) 
                ? ev.Organizer.OrganizationDescription 
                : "Professional event organizer",
            OrganizerEmail = !string.IsNullOrEmpty(ev.Organizer?.Email) 
                ? ev.Organizer.Email 
                : "Contact information not available",
            OrganizerPhone = !string.IsNullOrEmpty(ev.Organizer?.PhoneNumber) 
                ? ev.Organizer.PhoneNumber 
                : "Phone number not available",
            OrganizerWebsite = "" // Only map if you have this property
        };
         return View("Event-Detail", model);
    }




    [HttpGet("api/events")]
    public async Task<IActionResult> GetEventsApi()
    {
        try
        {
            var allEvents = await _eventService.GetAllEventsAsync();
            
            // Filter to only show today's and upcoming events (hide past events from customers)
            var today = DateTime.Today;
            var currentAndUpcomingEvents = allEvents.Where(e => e.Date.Date >= today).ToList();
            
            var eventDtos = currentAndUpcomingEvents.Select(e => new
            {
                id = e.EventId,
                title = e.Title,
                category = e.Category?.Name?.ToLower() ?? "other",
                venue = e.Venue?.Name?.ToLower() ?? "unknown",
                date = e.Date.ToString("yyyy-MM-dd"),
                time = e.Date.ToString("hh:mm tt"),
                price = e.TicketTypes?.Min(t => t.Price) ?? 0,
                image = e.EventBanner ?? "/images/default-event.jpg",
                location = e.Venue?.Address ?? "TBA",
                description = e.Description ?? ""
            }).ToList();

            return Json(eventDtos);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching events for API");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("api/categories")]
    public async Task<IActionResult> GetCategoriesApi()
    {
        try
        {
            var allEvents = await _eventService.GetAllEventsAsync();
            
            // Filter to only show categories from today's and upcoming events
            var today = DateTime.Today;
            var currentAndUpcomingEvents = allEvents.Where(e => e.Date.Date >= today).ToList();
            
            var categories = currentAndUpcomingEvents
                .Where(e => e.Category != null)
                .Select(e => e.Category.Name)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            return Json(categories);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching categories for API");
            return StatusCode(500, "Internal server error");
        }
    }

    [HttpGet("api/venues")]
    public async Task<IActionResult> GetVenuesApi()
    {
        try
        {
            var allEvents = await _eventService.GetAllEventsAsync();
            
            // Filter to only show venues from today's and upcoming events
            var today = DateTime.Today;
            var currentAndUpcomingEvents = allEvents.Where(e => e.Date.Date >= today).ToList();
            
            var venues = currentAndUpcomingEvents
                .Where(e => e.Venue != null)
                .Select(e => e.Venue.Name)
                .Distinct()
                .OrderBy(v => v)
                .ToList();

            return Json(venues);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching venues for API");
            return StatusCode(500, "Internal server error");
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    [Route("Error")]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
