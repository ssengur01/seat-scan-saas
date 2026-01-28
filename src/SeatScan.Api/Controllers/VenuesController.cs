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
public class VenuesController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ITenantContext _tenantContext;
    private readonly ILogger<VenuesController> _logger;

    public VenuesController(
        ApplicationDbContext context,
        ITenantContext tenantContext,
        ILogger<VenuesController> logger)
    {
        _context = context;
        _tenantContext = tenantContext;
        _logger = logger;
    }

    [HttpGet]
    public async Task<ActionResult<List<VenueDto>>> GetAll()
    {
        var venues = await _context.Venues
            .Select(v => new VenueDto
            {
                Id = v.Id,
                TenantId = v.TenantId,
                Name = v.Name,
                Description = v.Description,
                Address = v.Address,
                City = v.City,
                Country = v.Country,
                IsActive = v.IsActive
            })
            .ToListAsync();

        return Ok(venues);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<VenueDto>> GetById(Guid id)
    {
        var venue = await _context.Venues.FindAsync(id);

        if (venue == null)
        {
            return NotFound(new { message = "Venue not found" });
        }

        var dto = new VenueDto
        {
            Id = venue.Id,
            TenantId = venue.TenantId,
            Name = venue.Name,
            Description = venue.Description,
            Address = venue.Address,
            City = venue.City,
            Country = venue.Country,
            IsActive = venue.IsActive
        };

        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<VenueDto>> Create([FromBody] CreateVenueDto dto)
    {
        var venue = new Venue
        {
            Id = Guid.NewGuid(),
            TenantId = _tenantContext.TenantId!.Value,
            Name = dto.Name,
            Description = dto.Description,
            Address = dto.Address,
            City = dto.City,
            Country = dto.Country,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Venues.Add(venue);
        await _context.SaveChangesAsync();

        var result = new VenueDto
        {
            Id = venue.Id,
            TenantId = venue.TenantId,
            Name = venue.Name,
            Description = venue.Description,
            Address = venue.Address,
            City = venue.City,
            Country = venue.Country,
            IsActive = venue.IsActive
        };

        _logger.LogInformation("Venue created: {VenueId} by tenant {TenantId}", venue.Id, _tenantContext.TenantId);

        return CreatedAtAction(nameof(GetById), new { id = venue.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<VenueDto>> Update(Guid id, [FromBody] UpdateVenueDto dto)
    {
        var venue = await _context.Venues.FindAsync(id);

        if (venue == null)
        {
            return NotFound(new { message = "Venue not found" });
        }

        if (dto.Name != null) venue.Name = dto.Name;
        if (dto.Description != null) venue.Description = dto.Description;
        if (dto.Address != null) venue.Address = dto.Address;
        if (dto.City != null) venue.City = dto.City;
        if (dto.Country != null) venue.Country = dto.Country;
        if (dto.IsActive.HasValue) venue.IsActive = dto.IsActive.Value;

        venue.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var result = new VenueDto
        {
            Id = venue.Id,
            TenantId = venue.TenantId,
            Name = venue.Name,
            Description = venue.Description,
            Address = venue.Address,
            City = venue.City,
            Country = venue.Country,
            IsActive = venue.IsActive
        };

        _logger.LogInformation("Venue updated: {VenueId}", id);

        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var venue = await _context.Venues.FindAsync(id);

        if (venue == null)
        {
            return NotFound(new { message = "Venue not found" });
        }

        _context.Venues.Remove(venue);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Venue deleted: {VenueId}", id);

        return NoContent();
    }
}
