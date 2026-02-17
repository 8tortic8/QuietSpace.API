using CyberCafe.API.Data;
using CyberCafe.API.DTOs;
using CyberCafe.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace CyberCafe.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ZonesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ZonesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<ZoneDto>>> GetAllZones([FromQuery] string? type = null)
        {
            var query = _context.Zones.AsQueryable();

            if (!string.IsNullOrEmpty(type))
                query = query.Where(z => z.ZoneType == type);

            var zones = await query.ToListAsync();

            return Ok(zones.Select(z => new ZoneDto
            {
                Id = z.Id,
                Name = z.Name,
                Description = z.Description,
                ZoneType = z.ZoneType,
                PricePerHour = z.PricePerHour,
                IsAvailable = z.IsAvailable,
                ImageUrl = z.ImageUrl,
                Features = string.IsNullOrEmpty(z.Features)
                    ? null
                    : JsonSerializer.Deserialize<string[]>(z.Features)
            }).ToList());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ZoneDto>> GetZone(int id)
        {
            var zone = await _context.Zones.FindAsync(id);

            if (zone == null)
                return NotFound(new { message = "Zone not found" });

            return Ok(new ZoneDto
            {
                Id = zone.Id,
                Name = zone.Name,
                Description = zone.Description,
                ZoneType = zone.ZoneType,
                PricePerHour = zone.PricePerHour,
                IsAvailable = zone.IsAvailable,
                ImageUrl = zone.ImageUrl,
                Features = string.IsNullOrEmpty(zone.Features)
                    ? null
                    : JsonSerializer.Deserialize<string[]>(zone.Features)
            });
        }
    }
}