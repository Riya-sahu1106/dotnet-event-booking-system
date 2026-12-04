using System.ComponentModel.DataAnnotations;

namespace EventSphere360.API.DTOs;

public class EventCreateDto
{
    [Required, MaxLength(150)] public string Title { get; set; } = string.Empty;
    [MaxLength(2000)] public string Description { get; set; } = string.Empty;
    [Required, MaxLength(200)] public string Venue { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    [Range(1, 100000)] public int Capacity { get; set; }
    public bool IsPublished { get; set; }
}

public record EventResponse(
    int Id, string Title, string Description, string Venue,
    DateTime Date, int Capacity, bool IsPublished, int AvailableSeats);
