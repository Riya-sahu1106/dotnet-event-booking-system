using System.Security.Claims;
using EventSphere360.API.Data;
using EventSphere360.API.DTOs;
using EventSphere360.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere360.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EventsController : ControllerBase
{
    private readonly AppDbContext _db;
    public EventsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<EventResponse>>> GetAll()
    {
        var events = await _db.Events
            .Where(e => e.IsPublished)
            .OrderBy(e => e.Date)
            .ToListAsync();

        var result = new List<EventResponse>();
        foreach (var e in events)
        {
            var booked = await _db.Bookings.CountAsync(b => b.EventItemId == e.Id && !b.IsCancelled);
            result.Add(ToResponse(e, booked));
        }
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<EventResponse>> GetById(int id)
    {
        var e = await _db.Events.FindAsync(id);
        if (e == null || (!e.IsPublished && !User.IsInRole("Admin") && !User.IsInRole("Organiser")))
            return NotFound("Event not found.");
        var booked = await _db.Bookings.CountAsync(b => b.EventItemId == id && !b.IsCancelled);
        return Ok(ToResponse(e, booked));
    }

    [Authorize(Roles = "Admin,Organiser")]
    [HttpPost]
    public async Task<ActionResult<EventResponse>> Create(EventCreateDto dto)
    {
        if (dto.Date <= DateTime.Now) return BadRequest("Event date must be in the future.");
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var e = new EventItem
        {
            Title = dto.Title, Description = dto.Description, Venue = dto.Venue,
            Date = dto.Date, Capacity = dto.Capacity, IsPublished = dto.IsPublished,
            CreatedByUserId = userId
        };
        _db.Events.Add(e);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = e.Id }, ToResponse(e, 0));
    }

    [Authorize(Roles = "Admin,Organiser")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, EventCreateDto dto)
    {
        var e = await _db.Events.FindAsync(id);
        if (e == null) return NotFound("Event not found.");
        if (!User.IsInRole("Admin") && e.CreatedByUserId != int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!))
            return Forbid();
        var booked = await _db.Bookings.CountAsync(b => b.EventItemId == id && !b.IsCancelled);
        if (dto.Capacity < booked) return BadRequest($"Capacity cannot be lower than current bookings ({booked}).");
        e.Title = dto.Title; e.Description = dto.Description; e.Venue = dto.Venue;
        e.Date = dto.Date; e.Capacity = dto.Capacity; e.IsPublished = dto.IsPublished;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [Authorize(Roles = "Admin,Organiser")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var e = await _db.Events.FindAsync(id);
        if (e == null) return NotFound("Event not found.");
        if (!User.IsInRole("Admin") && e.CreatedByUserId != int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!))
            return Forbid();
        if (await _db.Bookings.AnyAsync(b => b.EventItemId == id && !b.IsCancelled))
            return BadRequest("Cancel active bookings before deleting this event.");
        _db.Events.Remove(e);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    private static EventResponse ToResponse(EventItem e, int booked) =>
        new(e.Id, e.Title, e.Description, e.Venue, e.Date, e.Capacity, e.IsPublished, Math.Max(0, e.Capacity - booked));
}
