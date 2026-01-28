using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SeatScan.Core.DTOs;
using SeatScan.Core.Entities;
using SeatScan.Core.Interfaces;
using SeatScan.Infrastructure.Data;

namespace SeatScan.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<RoomsController> _logger;

    public RoomsController(
        ApplicationDbContext context,
        ITenantContext tenantContext,
        ILogger<RoomsController> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<RoomDto>>> GetAll([FromQuery] Guid? venueId = null)
    {
        var query = _context.Rooms.AsQueryable();

        if (venueId.HasValue)
        {
            query = query.Where(r => r.VenueId == venueId.Value);
        }

        var rooms = await query
            .Select(r => new RoomDto
            {
                Id = r.Id,
                TenantId = r.TenantId,
                VenueId = r.VenueId,
                Name = r.Name,
                Description = r.Description,
                Capacity = r.Capacity,
                LayoutImageUrl = r.LayoutImageUrl,
                IsActive = r.IsActive
            })
            .ToListAsync();

        return Ok(rooms);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RoomDto>> GetById(Guid id)
    {
        var room = await _context.Rooms.FindAsync(id);

        if (room == null)
        {
            return NotFound(new { message = "Room not found" });
        }

        var dto = new RoomDto
        {
            Id = room.Id,
            TenantId = room.TenantId,
            VenueId = room.VenueId,
            Name = room.Name,
            Description = room.Description,
            Capacity = room.Capacity,
            LayoutImageUrl = room.LayoutImageUrl,
            IsActive = room.IsActive
        };

        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<RoomDto>> Create([FromBody] CreateRoomDto dto)
    {
        var venue = await _context.Venues.FindAsync(dto.VenueId);
        if (venue == null)
        {
            return BadRequest(new { message = "Venue not found" });
        }

        var room = new Room
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantContext.TenantId!.Value,
            VenueId = dto.VenueId,
            Name = dto.Name,
            Description = dto.Description,
            Capacity = dto.Capacity,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Rooms.Add(room);
        await _context.SaveChangesAsync();

        var result = new RoomDto
        {
            Id = room.Id,
            TenantId = room.TenantId,
            VenueId = room.VenueId,
            Name = room.Name,
            Description = room.Description,
            Capacity = room.Capacity,
            LayoutImageUrl = room.LayoutImageUrl,
            IsActive = room.IsActive
        };

        _logger.LogInformation("Room created: {RoomId} by tenant {TenantId}", room.Id, _tenantContext.TenantId);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<RoomDto>> Update(Guid id, [FromBody] UpdateRoomDto dto)
    {
        var room = await _context.Rooms.FindAsync(id);

        if (room == null)
        {
            return NotFound(new { message = "Room not found" });
        }

        if (dto.VenueId.HasValue)
        {
            var venue = await _context.Venues.FindAsync(dto.VenueId.Value);
            if (venue == null)
            {
                return BadRequest(new { message = "Venue not found" });
            }
            room.VenueId = dto.VenueId.Value;
        }

        if (dto.Name != null) room.Name = dto.Name;
        if (dto.Description != null) room.Description = dto.Description;
        if (dto.Capacity.HasValue) room.Capacity = dto.Capacity.Value;
        if (dto.LayoutImageUrl != null) room.LayoutImageUrl = dto.LayoutImageUrl;
        if (dto.IsActive.HasValue) room.IsActive = dto.IsActive.Value;

        room.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var result = new RoomDto
        {
            Id = room.Id,
            TenantId = room.TenantId,
            VenueId = room.VenueId,
            Name = room.Name,
            Description = room.Description,
            Capacity = room.Capacity,
            LayoutImageUrl = room.LayoutImageUrl,
            IsActive = room.IsActive
        };

        _logger.LogInformation("Room updated: {RoomId}", id);

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var room = await _context.Rooms.FindAsync(id);

        if (room == null)
        {
            return NotFound(new { message = "Room not found" });
        }

        _context.Rooms.Remove(room);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Room deleted: {RoomId}", id);

        return NoContent();
    }
}
