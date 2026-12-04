using System.Data;
using System.Security.Claims;
using EventSphere360.API.Data;
using EventSphere360.API.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere360.API.Controllers;

[ApiController]
[Authorize(Roles = "Participant")]
[Route("api/[controller]")]
public class BookingsController : ControllerBase
{
    private readonly AppDbContext _db;
    public BookingsController(AppDbContext db) => _db = db;

    [HttpPost("{eventId:int}")]
    public async Task<IActionResult> Book(int eventId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        await using var transaction = await _db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        var e = await _db.Events.FirstOrDefaultAsync(x => x.Id == eventId && x.IsPublished);
        if (e == null) return NotFound("Published event not found.");

        var existing = await _db.Bookings.FirstOrDefaultAsync(b =>
            b.EventItemId == eventId && b.ParticipantId == userId && !b.IsCancelled);
        if (existing != null) return Conflict("You already have an active booking for this event.");

        var count = await _db.Bookings.CountAsync(b => b.EventItemId == eventId && !b.IsCancelled);
        if (count >= e.Capacity) return Conflict("This event is full.");

        var booking = new Booking { EventItemId = eventId, ParticipantId = userId };
        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(new { booking.Id, booking.EventItemId, booking.BookedAtUtc, Message = "Booking confirmed." });
    }

    [HttpGet("mine")]
    public async Task<IActionResult> Mine()
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var bookings = await _db.Bookings
            .Where(b => b.ParticipantId == userId)
            .Include(b => b.EventItem)
            .OrderByDescending(b => b.BookedAtUtc)
            .Select(b => new
            {
                b.Id, b.IsCancelled, b.BookedAtUtc, b.CancelledAtUtc,
                Event = b.EventItem == null ? null : new
                {
                    b.EventItem.Id, b.EventItem.Title, b.EventItem.Date,
                    b.EventItem.Venue
                }
            }).ToListAsync();
        return Ok(bookings);
    }

    [HttpDelete("{bookingId:int}")]
    public async Task<IActionResult> Cancel(int bookingId)
    {
        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var booking = await _db.Bookings.FirstOrDefaultAsync(b => b.Id == bookingId && b.ParticipantId == userId);
        if (booking == null) return NotFound("Booking not found.");
        if (booking.IsCancelled) return BadRequest("Booking is already cancelled.");
        booking.IsCancelled = true;
        booking.CancelledAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return Ok(new { Message = "Booking cancelled. The seat is available again." });
    }
}
