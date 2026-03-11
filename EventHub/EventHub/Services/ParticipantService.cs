using Microsoft.EntityFrameworkCore;
using EventHub.Data;
using EventHub.Data.Models;
using EventHub.Services.Interfaces;

namespace EventHub.Services;

public class ParticipantService : IParticipantService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public ParticipantService(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<Participant>> GetAllParticipantsAsync()
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Participants
            .Include(p => p.Event)
            .Include(p => p.User)
            .ToListAsync();
    }

    public async Task<Participant?> GetParticipantByIdAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Participants
            .Include(p => p.Event)
            .Include(p => p.User)
            .Include(p => p.Ticket)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Participant>> GetParticipantsByEventAsync(int eventId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Participants
            .Where(p => p.EventId == eventId)
            .Include(p => p.User)
            .Include(p => p.Ticket)
            .ToListAsync();
    }

    public async Task<List<Participant>> GetParticipationsByUserAsync(string userId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Participants
            .Include(p => p.Event)
            .Where(p => p.UserId == userId)
            .ToListAsync();
    }

    public async Task<Participant> RegisterParticipantAsync(Participant participant)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        participant.RegisteredAt = DateTime.UtcNow;
        context.Participants.Add(participant);
        await context.SaveChangesAsync();
        return participant;
    }

    public async Task<bool> CheckInParticipantAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var participant = await context.Participants.FindAsync(id);
        if (participant == null)
            return false;

        participant.IsCheckedIn = true;
        participant.CheckedInAt = DateTime.UtcNow;
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UnregisterParticipantAsync(int id)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var participant = await context.Participants.FindAsync(id);
        if (participant == null)
            return false;

        context.Participants.Remove(participant);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsUserRegisteredAsync(int eventId, string userId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Participants
            .AnyAsync(p => p.EventId == eventId && p.UserId == userId);
    }
}