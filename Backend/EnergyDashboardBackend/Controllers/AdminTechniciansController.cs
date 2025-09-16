using EnergyDashboardBackend.Data;
using EnergyDashboardBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnergyDashboardBackend.Controllers;

[ApiController]
[Route("api/admin/technicians")]
[Authorize]
public class AdminTechniciansController : ControllerBase
{
    private readonly AppDbContext _db;
    public AdminTechniciansController(AppDbContext db) => _db = db;

    public record UpsertTechDto(string? Name, bool? IsActive);

    // (اختياري) لعرض القائمة بإذن الأدمن
    [HttpGet]
    public async Task<IActionResult> List() =>
        Ok(await _db.Technicians.AsNoTracking()
            .OrderBy(t => t.Name)
            .Select(t => new { id = t.TechnicianId, name = t.Name, isActive = t.IsActive })
            .ToListAsync());

    // POST /api/admin/technicians
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UpsertTechDto dto)
    {
        var name = dto.Name?.Trim();
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest(new { message = "Name is required." });

        var exists = await _db.Technicians.AnyAsync(t => t.Name == name);
        if (exists)
            return Conflict(new { message = "Technician already exists." });

        var tech = new Technician { Name = name, IsActive = dto.IsActive ?? true };
        _db.Technicians.Add(tech);
        await _db.SaveChangesAsync();

        return Ok(new { id = tech.TechnicianId, name = tech.Name, isActive = tech.IsActive });
    }

    // DELETE /api/admin/technicians/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        // محمي بفحص الاستخدام في اللوج
        var inUse = await _db.Logs.AnyAsync(l => l.TechnicianId == id);
        if (inUse) return Conflict(new { message = "Technician is used by logs." });

        var tech = await _db.Technicians.FindAsync(id);
        if (tech == null) return NotFound();

        _db.Technicians.Remove(tech);
        await _db.SaveChangesAsync();
        return Ok(new { ok = true });
    }
}
