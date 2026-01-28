using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SeatScan.Core.DTOs;
using SeatScan.Core.Entities;
using SeatScan.Core.Interfaces;
using SeatScan.Core.ValueObjects;
using SeatScan.Infrastructure.Data;

namespace SeatScan.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/seats")]
public class SeatsManagementController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<SeatsManagementController> _logger;

    public SeatsManagementController(
        ApplicationDbContext context,
        ITenantContext tenantContext,
        ILogger<SeatsManagementController> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<SeatDto>>> GetAll([FromQuery] Guid? roomId = null)
    {
        var query = _context.Seats.AsQueryable();

        if (roomId.HasValue)
        {
            query = query.Where(s => s.RoomId == roomId.Value);
        }

        var seats = await query
            .Select(s => new SeatDto
            {
                Id = s.Id,
                TenantId = s.TenantId,
                RoomId = s.RoomId,
                PublicId = s.PublicId.Value,
                Name = s.Name,
                QRCodeValue = s.QRCodeValue,
                Status = s.Status,
                Coordinates = s.Coordinates != null ? new CoordinatesDto
                {
                    X = s.Coordinates.X,
                    Y = s.Coordinates.Y,
                    Width = s.Coordinates.Width,
                    Height = s.Coordinates.Height
                } : null
            })
            .ToListAsync();

        return Ok(seats);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<SeatDto>> GetById(Guid id)
    {
        var seat = await _context.Seats.FindAsync(id);

        if (seat == null)
        {
            return NotFound(new { message = "Seat not found" });
        }

        var dto = new SeatDto
        {
            Id = seat.Id,
            TenantId = seat.TenantId,
            RoomId = seat.RoomId,
            PublicId = seat.PublicId.Value,
            Name = seat.Name,
            QRCodeValue = seat.QRCodeValue,
            Status = seat.Status,
            Coordinates = seat.Coordinates != null ? new CoordinatesDto
            {
                X = seat.Coordinates.X,
                Y = seat.Coordinates.Y,
                Width = seat.Coordinates.Width,
                Height = seat.Coordinates.Height
            } : null
        };

        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<SeatDto>> Create([FromBody] CreateSeatDto dto)
    {
        var room = await _context.Rooms.FindAsync(dto.RoomId);
        if (room == null)
        {
            return BadRequest(new { message = "Room not found" });
        }

        var publicId = PublicId.Generate();
        var tenant = await _context.Tenants.FindAsync(_tenantContext.TenantId!.Value);
        var qrCodeValue = $"https://{tenant!.Slug.Value}.seatscan.app/s/{publicId.Value}";

        var seat = new Seat
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantContext.TenantId!.Value,
            RoomId = dto.RoomId,
            PublicId = publicId,
            Name = dto.Name,
            QRCodeValue = qrCodeValue,
            Status = Core.Enums.SeatStatus.Active,
            Coordinates = dto.Coordinates != null ? NormalizedCoordinates.Create(
                dto.Coordinates.X,
                dto.Coordinates.Y,
                dto.Coordinates.Width,
                dto.Coordinates.Height
            ) : null,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Seats.Add(seat);
        await _context.SaveChangesAsync();

        var result = new SeatDto
        {
            Id = seat.Id,
            TenantId = seat.TenantId,
            RoomId = seat.RoomId,
            PublicId = seat.PublicId.Value,
            Name = seat.Name,
            QRCodeValue = seat.QRCodeValue,
            Status = seat.Status,
            Coordinates = seat.Coordinates != null ? new CoordinatesDto
            {
                X = seat.Coordinates.X,
                Y = seat.Coordinates.Y,
                Width = seat.Coordinates.Width,
                Height = seat.Coordinates.Height
            } : null
        };

        _logger.LogInformation("Seat created: {SeatId} by tenant {TenantId}", seat.Id, _tenantContext.TenantId);

        return CreatedAtAction(nameof(GetById), new { id = seat.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<SeatDto>> Update(Guid id, [FromBody] UpdateSeatDto dto)
    {
        var seat = await _context.Seats.FindAsync(id);

        if (seat == null)
        {
            return NotFound(new { message = "Seat not found" });
        }

        if (dto.RoomId.HasValue)
        {
            var room = await _context.Rooms.FindAsync(dto.RoomId.Value);
            if (room == null)
            {
                return BadRequest(new { message = "Room not found" });
            }
            seat.RoomId = dto.RoomId.Value;
        }

        if (dto.Name != null) seat.Name = dto.Name;
        if (dto.Status.HasValue) seat.Status = dto.Status.Value;
        if (dto.Coordinates != null)
        {
            seat.Coordinates = NormalizedCoordinates.Create(
                dto.Coordinates.X,
                dto.Coordinates.Y,
                dto.Coordinates.Width,
                dto.Coordinates.Height
            );
        }

        seat.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var result = new SeatDto
        {
            Id = seat.Id,
            TenantId = seat.TenantId,
            RoomId = seat.RoomId,
            PublicId = seat.PublicId.Value,
            Name = seat.Name,
            QRCodeValue = seat.QRCodeValue,
            Status = seat.Status,
            Coordinates = seat.Coordinates != null ? new CoordinatesDto
            {
                X = seat.Coordinates.X,
                Y = seat.Coordinates.Y,
                Width = seat.Coordinates.Width,
                Height = seat.Coordinates.Height
            } : null
        };

        _logger.LogInformation("Seat updated: {SeatId}", id);

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var seat = await _context.Seats.FindAsync(id);

        if (seat == null)
        {
            return NotFound(new { message = "Seat not found" });
        }

        _context.Seats.Remove(seat);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Seat deleted: {SeatId}", id);

        return NoContent();
    }
}
