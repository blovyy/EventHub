using Microsoft.EntityFrameworkCore;
using EventHub.Data;
using EventHub.Data.Models;
using EventHub.Services.Interfaces;

namespace EventHub.Services;

public class ParticipantService : IParticipantService
{
    private readonly ApplicationDbContext _context;

    public ParticipantService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<Participant>> GetAllParticipantsAsync()
    {
        return await _context.Participants
            .Include(p => p.Event)
            .Include(p => p.User)
            .ToListAsync();
    }

    public async Task<Participant?> GetParticipantByIdAsync(int id)
    {
        return await _context.Participants
            .Include(p => p.Event)
            .Include(p => p.User)
            .Include(p => p.Ticket)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<List<Participant>> GetParticipantsByEventAsync(int eventId)
    {
        return await _context.Participants
            .Where(p => p.EventId == eventId)
            .Include(p => p.User)
            .Include(p => p.Ticket)
            .ToListAsync();
    }

    public async Task<Participant> RegisterParticipantAsync(Participant participant)
    {
        participant.RegisteredAt = DateTime.UtcNow;
        _context.Participants.Add(participant);
        await _context.SaveChangesAsync();
        return participant;
    }

    public async Task<bool> CheckInParticipantAsync(int id)
    {
        var participant = await _context.Participants.FindAsync(id);
        if (participant == null)
            return false;

        participant.IsCheckedIn = true;
        participant.CheckedInAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UnregisterParticipantAsync(int id)
    {
        var participant = await _context.Participants.FindAsync(id);
        if (participant == null)
            return false;

        _context.Participants.Remove(participant);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> IsUserRegisteredAsync(int eventId, string userId)
    {
        return await _context.Participants
            .AnyAsync(p => p.EventId == eventId && p.UserId == userId);
    }
}