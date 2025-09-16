using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnergyDashboardBackend.Data;
using EnergyDashboardBackend.Models;
using System.Reflection;

namespace EnergyDashboardBackend.Controllers
{
    [ApiController]
    [Route("api/admin/logs")]
    [Authorize]
    public class AdminLogsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdminLogsController(AppDbContext db) => _db = db;

        public class UpdateLogDto
        {
            public string? Note   { get; set; } // اسم الملاحظة أو رقم NoteId
            public string? Tech   { get; set; } // اسم الفني أو رقم TechnicianId
            public string? Action { get; set; } // الحل -> Solution
        }

        // Helpers
        static string? GetStringProp(object obj, params string[] names)
        {
            foreach (var n in names)
            {
                var p = obj.GetType().GetProperty(n, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (p != null && p.PropertyType == typeof(string))
                    return (string?)p.GetValue(obj);
            }
            return null;
        }
        static int? GetIntProp(object obj, params string[] names)
        {
            foreach (var n in names)
            {
                var p = obj.GetType().GetProperty(n, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                if (p != null && (p.PropertyType == typeof(int) || p.PropertyType == typeof(int?)))
                    return (int?)p.GetValue(obj);
            }
            return null;
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateLogDto dto)
        {
            var log = await _db.Logs.FirstOrDefaultAsync(l => l.LogId == id);
            if (log == null) return NotFound(new { message = "Log not found" });

            // ----- Note / NoteId -----
            if (dto.Note != null)
            {
                if (string.IsNullOrWhiteSpace(dto.Note))
                {
                    // تفريغ
                    var noteIdProp = log.GetType().GetProperty("NoteId", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                    if (noteIdProp != null) noteIdProp.SetValue(log, null);
                }
                else
                {
                    // لو رقم:
                    if (int.TryParse(dto.Note, out var noteIdVal))
                    {
                        var noteIdProp = log.GetType().GetProperty("NoteId", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                        if (noteIdProp == null) return UnprocessableEntity(new { message = "Log entity has no NoteId" });
                        noteIdProp.SetValue(log, noteIdVal);
                    }
                    else
                    {
                        // ابحث بالاسم (نلتقط أول خاصية نصية معقولة)
                        var notes = await _db.Set<Note>().AsNoTracking().ToListAsync();
                        var note = notes.FirstOrDefault(n =>
                        {
                            var label = GetStringProp(n, "Name", "Title", "Text", "Label", "NoteText");
                            return label != null && string.Equals(label, dto.Note, StringComparison.OrdinalIgnoreCase);
                        });
                        if (note == null) return BadRequest(new { message = $"Unknown note '{dto.Note}'" });

                        var key = GetIntProp(note, "NoteId", "Id", "Key");
                        var noteIdProp = log.GetType().GetProperty("NoteId", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                        if (noteIdProp == null || !key.HasValue)
                            return UnprocessableEntity(new { message = "Cannot map NoteId on Log entity." });
                        noteIdProp.SetValue(log, key.Value);
                    }
                }
            }

            // ----- Technician / TechnicianId -----
            if (dto.Tech != null)
            {
                if (string.IsNullOrWhiteSpace(dto.Tech))
                {
                    var techIdProp = log.GetType().GetProperty("TechnicianId", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                    if (techIdProp != null) techIdProp.SetValue(log, null);
                }
                else
                {
                    if (int.TryParse(dto.Tech, out var techIdVal))
                    {
                        var techIdProp = log.GetType().GetProperty("TechnicianId", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                        if (techIdProp == null) return UnprocessableEntity(new { message = "Log entity has no TechnicianId" });
                        techIdProp.SetValue(log, techIdVal);
                    }
                    else
                    {
                        var techs = await _db.Set<Technician>().AsNoTracking().ToListAsync();
                        var tech = techs.FirstOrDefault(t =>
                        {
                            var name = GetStringProp(t, "Name", "FullName");
                            return name != null && string.Equals(name, dto.Tech, StringComparison.OrdinalIgnoreCase);
                        });
                        if (tech == null) return BadRequest(new { message = $"Unknown technician '{dto.Tech}'" });

                        var key = GetIntProp(tech, "TechnicianId", "Id", "Key");
                        var techIdProp = log.GetType().GetProperty("TechnicianId", BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                        if (techIdProp == null || !key.HasValue)
                            return UnprocessableEntity(new { message = "Cannot map TechnicianId on Log entity." });
                        techIdProp.SetValue(log, key.Value);
                    }
                }
            }

            // ----- Solution (Action) -----
            if (dto.Action != null)
            {
                // نجرب أسماء شائعة للحقل النصّي
                var candidates = new[] { "Solution", "Action", "Resolution", "Fix", "Comment" };
                var set = false;
                foreach (var nProp in candidates)
                {
                    var p = log.GetType().GetProperty(nProp, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
                    if (p != null && p.PropertyType == typeof(string))
                    {
                        p.SetValue(log, dto.Action);
                        set = true;
                        break;
                    }
                }
                if (!set) return UnprocessableEntity(new { message = "No writable string property found for Solution/Action on Log." });
            }

            await _db.SaveChangesAsync();
            return Ok(new { ok = true });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var log = await _db.Logs.FirstOrDefaultAsync(l => l.LogId == id);
            if (log == null) return NotFound(new { message = "Log not found" });

            _db.Logs.Remove(log);
            await _db.SaveChangesAsync();
            return Ok(new { ok = true });
        }
    }
}
