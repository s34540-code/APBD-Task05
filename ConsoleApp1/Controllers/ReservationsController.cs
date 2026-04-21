using ConsoleApp1.Data;
using Microsoft.AspNetCore.Mvc;
using ConsoleApp1.Models;
using System.Linq;

namespace ConsoleApp1.Controllers;

[ApiController]
[Route("api/[controller]")] 
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetReservations([FromQuery] DateTime? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
      
        var query = SharedData.Reservations.AsEnumerable();

        if (date.HasValue) 
            query = query.Where(r => r.Date.Date == date.Value.Date);
            
        if (!string.IsNullOrEmpty(status)) 
            
            query = query.Where(r => r.Status.ToString().Equals(status, StringComparison.OrdinalIgnoreCase));
            
        if (roomId.HasValue) 
            query = query.Where(r => r.RoomId == roomId);

        return Ok(query.ToList());
    }

    [HttpPost]
    public IActionResult Create(Reservation res)
    {
        if (res.EndTime <= res.StartTime) return BadRequest("EndTime must be later than StartTime.");

        var room = SharedData.Rooms.FirstOrDefault(r => r.Id == res.RoomId);
        if (room == null) return NotFound("Room not found.");
        if (!room.IsActive) return BadRequest("The selected room is inactive.");

        bool isOverlapping = SharedData.Reservations.Any(r => 
            r.RoomId == res.RoomId && 
            r.Date.Date == res.Date.Date &&
            res.StartTime < r.EndTime && res.EndTime > r.StartTime);

        if (isOverlapping) return Conflict("The room is already reserved for these hours.");

        res.Id = SharedData.Reservations.Any() ? SharedData.Reservations.Max(r => r.Id) + 1 : 1;
        SharedData.Reservations.Add(res);
        
        
        return CreatedAtAction(nameof(GetReservations), new { id = res.Id }, res);
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var res = SharedData.Reservations.FirstOrDefault(r => r.Id == id);
        if (res == null) return NotFound();
        SharedData.Reservations.Remove(res);
        return NoContent();
    }
}