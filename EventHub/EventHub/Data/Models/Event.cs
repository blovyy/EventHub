using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EventHub.Data.Models;

public class Event
{
    [Key]
    public int Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    [StringLength(500)]
    public string Location { get; set; } = string.Empty;

    public string? ImageUrl { get; set; }

    public int MaxParticipants { get; set; }

    public decimal Price { get; set; }

    // 👇 СТАТУС МОДЕРАЦИИ
    public EventModerationStatus ModerationStatus { get; set; } = EventModerationStatus.Pending;

    public DateTime? ModeratedAt { get; set; }

    public string? ModeratedById { get; set; }

    [ForeignKey("ModeratedById")]
    public virtual ApplicationUser? ModeratedBy { get; set; }

    // 👇 СТАТУС МЕРОПРИЯТИЯ
    public EventStatus Status { get; set; } = EventStatus.Draft;

    public int? CategoryId { get; set; }

    [ForeignKey("CategoryId")]
    public virtual Category? Category { get; set; }

    public string? OrganizerId { get; set; }

    [ForeignKey("OrganizerId")]
    public virtual ApplicationUser? Organizer { get; set; }

    public virtual ICollection<Participant> Participants { get; set; } = new List<Participant>();

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}

// 👇 ЭТОТ ENUM ДОЛЖЕН БЫТЬ
public enum EventModerationStatus
{
    Pending,     // Ожидает модерации
    Approved,    // Одобрено
    Rejected     // Отклонено
}

// 👇 ЭТОТ ENUM ДОЛЖЕН БЫТЬ
public enum EventStatus
{
    Draft,      // Черновик
    Published,  // Опубликовано
    Cancelled,  // Отменено
    Completed   // Завершено
}