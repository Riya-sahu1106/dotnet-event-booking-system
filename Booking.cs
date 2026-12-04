namespace EventSphere360.API.Models;

public class Booking
{
    public int Id { get; set; }
    public int EventItemId { get; set; }
    public EventItem? EventItem { get; set; }
    public int ParticipantId { get; set; }
    public AppUser? Participant { get; set; }
    public DateTime BookedAtUtc { get; set; } = DateTime.UtcNow;
    public DateTime? CancelledAtUtc { get; set; }
    public bool IsCancelled { get; set; }
}
