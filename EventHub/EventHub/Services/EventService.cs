using Microsoft.EntityFrameworkCore;
using EventHub.Data;
using EventHub.Data.Models;
using EventHub.Services.Interfaces;

namespace EventHub.Services;

public class EventService : IEventService
{
    private readonly ApplicationDbContext _context;

    public EventService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Event>> GetAllEventsAsync()
    {
        return await _context.Events
            .Include(e => e.Organizer)
            .Include(e => e.Participants)
            .OrderByDescending(e => e.StartDate)
            .ToListAsync();
    }

    public async Task<Event?> GetEventByIdAsync(int id)
    {
        return await _context.Events
            .Include(e => e.Organizer)
            .Include(e => e.Participants)
            .ThenInclude(p => p.User)
            .Include(e => e.Tickets)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<List<Event>> GetEventsByOrganizerAsync(string organizerId)
    {
        return await _context.Events
            .Where(e => e.OrganizerId == organizerId)
            .OrderByDescending(e => e.StartDate)
            .ToListAsync();
    }

    public async Task<Event> CreateEventAsync(Event eventItem)
    {
        eventItem.CreatedAt = DateTime.UtcNow;
        _context.Events.Add(eventItem);
        await _context.SaveChangesAsync();
        return eventItem;
    }

    public async Task<Event?> UpdateEventAsync(int id, Event eventItem)
    {
        var existingEvent = await _context.Events.FindAsync(id);
        if (existingEvent == null)
            return null;

        existingEvent.Title = eventItem.Title;
        existingEvent.Description = eventItem.Description;
        existingEvent.StartDate = eventItem.StartDate;
        existingEvent.EndDate = eventItem.EndDate;
        existingEvent.Location = eventItem.Location;
        existingEvent.ImageUrl = eventItem.ImageUrl;
        existingEvent.MaxParticipants = eventItem.MaxParticipants;
        existingEvent.Price = eventItem.Price;
        existingEvent.Status = eventItem.Status;
        existingEvent.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return existingEvent;
    }

    public async Task<bool> DeleteEventAsync(int id)
    {
        var eventItem = await _context.Events.FindAsync(id);
        if (eventItem == null)
            return false;

        _context.Events.Remove(eventItem);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EventExistsAsync(int id)
    {
        return await _context.Events.AnyAsync(e => e.Id == id);
    }

    public async Task<List<Event>> GetUpcomingEventsAsync(int count = 10)
    {
        return await _context.Events
            .Where(e => e.StartDate > DateTime.UtcNow && e.Status == EventStatus.Published)
            .OrderBy(e => e.StartDate)
            .Take(count)
            .ToListAsync();
    }
}