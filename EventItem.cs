using System.ComponentModel.DataAnnotations;

namespace EventSphere360.API.Models;

public class EventItem
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(200)]
    public string Venue { get; set; } = string.Empty;

    public DateTime Date { get; set; }

    [Range(1, 100000)]
    public int Capacity { get; set; }

    public bool IsPublished { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public int CreatedByUserId { get; set; }
    public AppUser? CreatedBy { get; set; }

    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
}
