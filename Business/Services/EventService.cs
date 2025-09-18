using EventTicketingWebApp.Business.Interfaces;
using EventTicketingWebApp.Data;
using EventTicketingWebApp.Helpers;
using EventTicketingWebApp.Models;
using Microsoft.EntityFrameworkCore;

namespace EventTicketingWebApp.Business.Services
{
    public class EventService : IEventService

    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<EventService> _logger;


        public EventService(ApplicationDbContext context, ILogger<EventService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<bool> DeleteEventAsync(Guid eventId)
        {
            try
            {
                var existingEvent = await _context.Events.FindAsync(eventId);
                if (existingEvent == null) return false;

                _context.Events.Remove(existingEvent);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in DeleteEventAsync: {ex.Message}");
                return false;
            }
        }

        public async Task<List<AdminEventViewModel>> GetAllEventsAsync()
        {
            try
            {
                var events = await _context.Events
                    .Include(e => e.Category)
                    .Include(e => e.Venue)
                    .Select(e => new AdminEventViewModel
                    {
                        EventID = e.EventId,
                        Name = e.Title,
                        CategoryID = e.CategoryId,
                        VenueID = e.VenueId,
                        DateTime = e.Date,
                        Price = 0, // implement price logic if needed
                        Capacity = e.Venue.Capacity,
                        Description = e.Description,
                        CategoryName = e.Category.Name,
                        VenueName = e.Venue.Name
                    })
                    .ToListAsync();

                return events;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetAllEventsAsync: {ex.Message}");
                throw new Exception("Unable to retrieve events at this time.");
            }
        }

        public async Task<AdminEventViewModel> GetEventByIdAsync(Guid eventId)
        {
            try
            {
                var e = await _context.Events
                    .Include(ev => ev.Category)
                    .Include(ev => ev.Venue)
                    .FirstOrDefaultAsync(ev => ev.EventId == eventId);

                if (e == null) return null!;

                return new AdminEventViewModel
                {
                    EventID = e.EventId,
                    Name = e.Title,
                    CategoryID = e.CategoryId,
                    VenueID = e.VenueId,
                    DateTime = e.Date,
                    Price = 0,
                    Capacity = e.Venue.Capacity,
                    Description = e.Description,
                    CategoryName = e.Category.Name,
                    VenueName = e.Venue.Name
                };
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetEventByIdAsync: {ex.Message}");
                throw new Exception("Unable to retrieve the event.");
            }
        }

        public async Task<bool> UpdateEventAsync(AdminEventViewModel model)
        {
            try
            {
                var existingEvent = await _context.Events.FindAsync(model.EventID);
                if (existingEvent == null) return false;

                existingEvent.Title = model.Name;
                existingEvent.Description = model.Description;
                existingEvent.Date = model.DateTime;
                existingEvent.CategoryId = model.CategoryID;
                existingEvent.VenueId = model.VenueID;

                _context.Events.Update(existingEvent);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in UpdateEventAsync: {ex.Message}");
                return false;
            }
        }

        Task<bool> IEventService.CreateEventAsync(AdminEventViewModel model)
        {
            throw new NotImplementedException();
        }

        Task<bool> IEventService.DeleteEventAsync(Guid eventId)
        {
            throw new NotImplementedException();
        }

        Task<List<AdminEventViewModel>> IEventService.GetAllEventsAsync()
        {
            throw new NotImplementedException();
        }

        Task<AdminEventViewModel> IEventService.GetEventByIdAsync(Guid eventId)
        {
            throw new NotImplementedException();
        }

        Task<bool> IEventService.UpdateEventAsync(AdminEventViewModel model)
        {
            throw new NotImplementedException();
        }
    }

    [Serializable]
    internal class ServiceException : Exception
    {
        public ServiceException()
        {
        }

        public ServiceException(string? message) : base(message)
        {
        }

        public ServiceException(string? message, Exception? innerException) : base(message, innerException)
        {
        }
    }
}
