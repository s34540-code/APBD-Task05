using ConsoleApp1.Data;
using Microsoft.AspNetCore.Mvc;
using ConsoleApp1.Models;

namespace ConsoleApp1.Controllers;

[ApiController]
    [Route("api/[controller]")]
    public class RoomsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
        {
            var query = SharedData.Rooms.AsQueryable();

            if (minCapacity.HasValue) query = query.Where(r => r.Capacity >= minCapacity);
            if (hasProjector.HasValue) query = query.Where(r => r.HasProjector == hasProjector);
            if (activeOnly.HasValue && activeOnly.Value) query = query.Where(r => r.IsActive);

            return Ok(query.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var room = SharedData.Rooms.FirstOrDefault(r => r.Id == id);
            return room == null ? NotFound() : Ok(room);
        }

        [HttpGet("building/{buildingCode}")]
        public IActionResult GetByBuilding(string buildingCode)
        {
            var rooms = SharedData.Rooms.Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase));
            return Ok(rooms);
        }

        [HttpPost]
        public IActionResult Create(Room room)
        {
            room.Id = SharedData.Rooms.Max(r => r.Id) + 1;
            SharedData.Rooms.Add(room);
            return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, Room updatedRoom)
        {
            var index = SharedData.Rooms.FindIndex(r => r.Id == id);
            if (index == -1) return NotFound();

            updatedRoom.Id = id;
            SharedData.Rooms[index] = updatedRoom;
            return Ok(updatedRoom);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var room = SharedData.Rooms.FirstOrDefault(r => r.Id == id);
            if (room == null) return NotFound();

            if (SharedData.Reservations.Any(res => res.RoomId == id))
                return Conflict("Cannot delete room that already exists.");

            SharedData.Rooms.Remove(room);
            return NoContent();
        }
    }