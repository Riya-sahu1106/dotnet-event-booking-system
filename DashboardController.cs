using EventSphere360.API.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EventSphere360.API.Controllers;

[ApiController]
[Authorize(Roles = "Admin,Organiser")]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly AppDbContext _db;
    public DashboardController(AppDbContext db) => _db = db;

    [HttpGet("summary")]
    public async Task<IActionResult> Summary()
    {
        var totalEvents = await _db.Events.CountAsync();
        var publishedEvents = await _db.Events.CountAsync(e => e.IsPublished);
        var activeBookings = await _db.Bookings.CountAsync(b => !b.IsCancelled);
        var cancelledBookings = await _db.Bookings.CountAsync(b => b.IsCancelled);
        return Ok(new { totalEvents, publishedEvents, activeBookings, cancelledBookings });
    }
}
