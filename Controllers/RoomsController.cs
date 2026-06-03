namespace BookingApi.Controllers;

using BookingApi.Data;
using BookingApi.Models;
using BookingApi.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly BookingDbContext _context;

    public RoomsController(BookingDbContext context)
    {
        _context = context;
    }

    // GET: api/Rooms
    [HttpGet]
    public async Task<ActionResult<IEnumerable<RoomDto>>> GetRooms()
    {
        var rooms = await _context.Rooms
            .Select(r => new RoomDto
            {
                Id = r.Id,
                Name = r.Name,
                Description = r.Description,
                Capacity = r.Capacity,
                PricePerNight = r.PricePerNight,
                IsAvailable = r.IsAvailable
            })
            .ToListAsync();

        return Ok(rooms);
    }

    // GET: api/Rooms/5
    [HttpGet("{id}")]
    public async Task<ActionResult<RoomDto>> GetRoom(int id)
    {
        var room = await _context.Rooms.FindAsync(id);

        if (room == null)
        {
            return NotFound();
        }

        var roomDto = new RoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Description = room.Description,
            Capacity = room.Capacity,
            PricePerNight = room.PricePerNight,
            IsAvailable = room.IsAvailable
        };

        return Ok(roomDto);
    }

    // POST: api/Rooms
    [HttpPost]
    public async Task<ActionResult<RoomDto>> PostRoom(RoomCreateDto createDto)
    {
        var room = new Room
        {
            Name = createDto.Name,
            Description = createDto.Description,
            Capacity = createDto.Capacity,
            PricePerNight = createDto.PricePerNight,
            IsAvailable = createDto.IsAvailable
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        var roomDto = new RoomDto
        {
            Id = room.Id,
            Name = room.Name,
            Description = room.Description,
            Capacity = room.Capacity,
            PricePerNight = room.PricePerNight,
            IsAvailable = room.IsAvailable
        };

        return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, roomDto);
    }

    // PUT: api/Rooms/5
    [HttpPut("{id}")]
    public async Task<IActionResult> PutRoom(int id, RoomUpdateDto updateDto)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return NotFound();
        }

        room.Name = updateDto.Name;
        room.Description = updateDto.Description;
        room.Capacity = updateDto.Capacity;
        room.PricePerNight = updateDto.PricePerNight;
        room.IsAvailable = updateDto.IsAvailable;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!RoomExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // DELETE: api/Rooms/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        var room = await _context.Rooms.FindAsync(id);
        if (room == null)
        {
            return NotFound();
        }

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool RoomExists(int id)
    {
        return _context.Rooms.Any(e => e.Id == id);
    }
}
