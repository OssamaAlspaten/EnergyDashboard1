using EnergyDashboardBackend.Data;
using EnergyDashboardBackend.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EnergyDashboardBackend.Controllers;

[ApiController]
[Route("api/admin/notes")]
[Authorize]
public class AdminNotesController : ControllerBase
{
    private readonly AppDbContext _db;
    public AdminNotesController(AppDbContext db) => _db = db;

    // نستقبل الاسم كما يظهر للمستخدم
    public record UpsertNoteDto(string? Name, bool? IsActive);

    // GET: /api/admin/notes
    // نعيد { id, name, isActive } حيث name = Text في الداتابيس
    [HttpGet]
    public async Task<IActionResult> List() =>
        Ok(await _db.Notes
            .AsNoTracking()
            .OrderBy(n => n.Text)
            .Select(n => new
            {
                id = n.NoteId,
                name = n.Text,          // <-- Text هو اسم الحقل في الجدول
                isActive = n.IsActive
            })
            .ToListAsync());

    // POST: /api/admin/notes
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UpsertNoteDto dto)
    {
        var name = dto.Name?.Trim();
        if (string.IsNullOrWhiteSpace(name))
            return BadRequest(new { message = "Name is required." });

        var exists = await _db.Notes.AnyAsync(n => n.Text == name);   // <-- قارن على Text
        if (exists)
            return Conflict(new { message = "Note already exists." });

        var note = new Note
        {
            Text = name,                                              // <-- خزّن في Text
            IsActive = dto.IsActive ?? true
        };

        _db.Notes.Add(note);
        await _db.SaveChangesAsync();

        return Ok(new
        {
            id = note.NoteId,
            name = note.Text,
            isActive = note.IsActive
        });
    }

    // DELETE: /api/admin/notes/{id}
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        // لا نحذف إن كانت مستخدمة في اللوج
        var inUse = await _db.Logs.AnyAsync(l => l.NoteId == id);
        if (inUse) return Conflict(new { message = "Note is used by logs." });

        var note = await _db.Notes.FindAsync(id);
        if (note == null) return NotFound();

        _db.Notes.Remove(note);
        await _db.SaveChangesAsync();
        return Ok(new { ok = true });
    }
}
