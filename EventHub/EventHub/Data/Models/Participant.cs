using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Sockets;

namespace EventHub.Data.Models;

public class Participant
{
    [Key]
    public int Id { get; set; }

    // Связь с пользователем (если зарегистрирован)
    public string? UserId { get; set; }

    [ForeignKey("UserId")]
    public virtual ApplicationUser? User { get; set; }

    // Для незарегистрированных участников
    [StringLength(100)]
    public string? FullName { get; set; }

    [EmailAddress]
    [StringLength(100)]
    public string? Email { get; set; }

    [Phone]
    [StringLength(20)]
    public string? PhoneNumber { get; set; }

    // Связь с мероприятием
    public int EventId { get; set; }

    [ForeignKey("EventId")]
    public virtual Event Event { get; set; } = null!;

    // Связь с билетом
    public int? TicketId { get; set; }

    [ForeignKey("TicketId")]
    public virtual Ticket? Ticket { get; set; }

    public DateTime RegisteredAt { get; set; } = DateTime.UtcNow;

    public bool IsCheckedIn { get; set; } // Отметка о прибытии

    public DateTime? CheckedInAt { get; set; }
}