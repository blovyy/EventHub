using Microsoft.EntityFrameworkCore;
using EventHub.Data;
using EventHub.Data.Models;
using EventHub.Services.Interfaces;

namespace EventHub.Services;

public class EventService : IEventService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public EventService(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<Event>> GetAllEventsAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Events
            .OrderByDescending(e => e.StartDate)
            .ToListAsync();
    }

    public async Task<Event?> GetEventByIdAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Events
            .Include(e => e.Organizer)
            .Include(e => e.Participants)
                .ThenInclude(p => p.User)
            .Include(e => e.Tickets)
            .FirstOrDefaultAsync(e => e.Id == id);
    }

    public async Task<List<Event>> GetEventsByOrganizerAsync(string organizerId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Events
            .Where(e => e.OrganizerId == organizerId)
            .OrderByDescending(e => e.StartDate)
            .ToListAsync();
    }

    public async Task<Event> CreateEventAsync(Event eventItem)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        eventItem.CreatedAt = DateTime.UtcNow;
        context.Events.Add(eventItem);
        await context.SaveChangesAsync();
        return eventItem;
    }

    public async Task<Event?> UpdateEventAsync(int id, Event eventItem)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var existingEvent = await context.Events.FindAsync(id);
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

        await context.SaveChangesAsync();
        return existingEvent;
    }

    public async Task<bool> DeleteEventAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var eventItem = await context.Events.FindAsync(id);
        if (eventItem == null)
            return false;

        context.Events.Remove(eventItem);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> EventExistsAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Events.AnyAsync(e => e.Id == id);
    }

    public async Task<List<Event>> GetUpcomingEventsAsync(int count = 10)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Events
            .Where(e => e.StartDate > DateTime.UtcNow && e.Status == EventStatus.Published)
            .OrderBy(e => e.StartDate)
            .Take(count)
            .ToListAsync();
    }
}