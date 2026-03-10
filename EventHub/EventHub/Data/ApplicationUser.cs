using Microsoft.AspNetCore.Identity;
using EventHub.Data.Models;

namespace EventHub.Data;

public class ApplicationUser : IdentityUser
{
    // Пустой конструктор (обязательно!)
    public ApplicationUser() { }

    // Дополнительные поля
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    // Навигационные свойства
    public virtual ICollection<Event> CreatedEvents { get; set; } = new List<Event>();
    public virtual ICollection<Participant> Participations { get; set; } = new List<Participant>();
    public virtual ICollection<Ticket> PurchasedTickets { get; set; } = new List<Ticket>();
}