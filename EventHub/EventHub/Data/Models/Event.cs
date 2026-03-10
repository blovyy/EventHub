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

    public EventStatus Status { get; set; } = EventStatus.Draft;

    // 👇 ДОБАВЛЯЕМ CategoryId (внешний ключ)
    public int? CategoryId { get; set; }

    // 👇 ДОБАВЛЯЕМ Category (навигационное свойство)
    [ForeignKey("CategoryId")]
    public virtual Category? Category { get; set; }

    // Внешний ключ на организатора
    public string? OrganizerId { get; set; }

    [ForeignKey("OrganizerId")]
    public virtual ApplicationUser? Organizer { get; set; }

    // Навигационные свойства
    public virtual ICollection<Participant> Participants { get; set; } = new List<Participant>();

    public virtual ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}

public enum EventStatus
{
    Draft,      // Черновик
    Published,  // Опубликовано
    Cancelled,  // Отменено
    Completed   // Завершено
}