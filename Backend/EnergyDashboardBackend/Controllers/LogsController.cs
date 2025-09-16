using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnergyDashboardBackend.Data;
using EnergyDashboardBackend.Models;
using System.ComponentModel.DataAnnotations;

namespace EnergyDashboardBackend.Controllers
{
    // استخدمنا class بدل record لتفادي مشاكل الـ DataAnnotations
    public class AddLogDto
    {
        [Required] public string ScreenId { get; set; } = default!;
        [Required] public string ModuleId { get; set; } = default!;
        public string? Status { get; set; }
        public int? TechnicianId { get; set; }
        public int? NoteId { get; set; }
        public string? Solution { get; set; }
    }

    // (اختياري) لقبول الشكل القديم { moduleId, note, tech, action }
    public class LegacyLogDto
    {
        public string? ScreenId { get; set; }
        public string? ModuleId { get; set; }
        public string? Note { get; set; }
        public string? Tech { get; set; }
        public string? Action { get; set; }
    }

    [ApiController]
    [Route("api/[controller]")]
    public class LogsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public LogsController(AppDbContext db) => _db = db;

        // POST /api/logs  (الشكل الجديد المعتمد)
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] AddLogDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                // ابحث عن الموديول أو أنشئه
                var module = await _db.Modules
                    .SingleOrDefaultAsync(m => m.ScreenId == dto.ScreenId && m.ModuleId == dto.ModuleId);

                if (module is null)
                {
                    module = new Module
                    {
                        ScreenId = dto.ScreenId,
                        ModuleId = dto.ModuleId,
                        Status   = dto.Status ?? "Unknown"
                    };
                    _db.Modules.Add(module);
                    await _db.SaveChangesAsync();
                }

                if (!string.IsNullOrWhiteSpace(dto.Status))
                    module.Status = dto.Status;

                var log = new Log
                {
                    ModuleKey    = module.ModuleKey,
                    Date         = DateTime.UtcNow,
                    TechnicianId = dto.TechnicianId,
                    NoteId       = dto.NoteId,
                    Solution     = dto.Solution
                };

                _db.Logs.Add(log);
                await _db.SaveChangesAsync();

                // حاول قراءة آخر حالة من الـ View (لو غير موجود لا نفشل)
                object? latest = null;
                try
                {
                    latest = await _db.ModuleLatest
                        .AsNoTracking()
                        .FirstOrDefaultAsync(x => x.ModuleKey == module.ModuleKey);
                }
                catch { /* تجاهل أي خطأ في الـ View */ }

                return Ok(new
                {
                    ok = true,
                    moduleKey = module.ModuleKey,
                    moduleId  = module.ModuleId,
                    screenId  = module.ScreenId,
                    status    = module.Status,
                    latest
                });
            }
            catch (Exception ex)
            {
                // رجّع تفاصيل مفيدة للتشخيص
                return StatusCode(500, $"LOG_ADD_FAILED: {ex.GetType().Name}: {ex.Message}");
            }
        }

        // (اختياري) POST /api/logs/legacy  لقبول JSON القديم {moduleId,note,tech,action}
        [HttpPost("legacy")]
        public async Task<IActionResult> AddLegacy([FromBody] LegacyLogDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto?.ModuleId))
                return BadRequest(new { message = "moduleId is required" });

            if (string.IsNullOrWhiteSpace(dto.ScreenId))
            {
                dto.ScreenId = await _db.Modules.AsNoTracking()
                    .Where(m => m.ModuleId == dto.ModuleId)
                    .Select(m => m.ScreenId)
                    .FirstOrDefaultAsync();

                if (string.IsNullOrWhiteSpace(dto.ScreenId))
                    return BadRequest(new { message = "screenId is required" });
            }

            int? technicianId = null, noteId = null;

            if (!string.IsNullOrWhiteSpace(dto.Tech))
            {
                technicianId = await _db.Technicians.AsNoTracking()
                    .Where(t => t.Name == dto.Tech)
                    .Select(t => (int?)t.TechnicianId)
                    .FirstOrDefaultAsync();
            }

            if (!string.IsNullOrWhiteSpace(dto.Note))
            {
                noteId = await _db.Notes.AsNoTracking()
                    .Where(n => n.Text == dto.Note)
                    .Select(n => (int?)n.NoteId)
                    .FirstOrDefaultAsync();
            }

            var addDto = new AddLogDto
            {
                ScreenId     = dto.ScreenId!,
                ModuleId     = dto.ModuleId!,
                TechnicianId = technicianId,
                NoteId       = noteId,
                Solution     = dto.Action
            };

            return await Add(addDto);
        }

        // GET /api/logs/{screenId}/{moduleId}
        [HttpGet("{screenId}/{moduleId}")]
        public async Task<IActionResult> GetByScreenModule(string screenId, string moduleId, [FromQuery] int take = 50)
        {
            var module = await _db.Modules.AsNoTracking()
                .SingleOrDefaultAsync(m => m.ScreenId == screenId && m.ModuleId == moduleId);

            if (module is null) return Ok(Array.Empty<object>());

            var logs = await _db.Logs.AsNoTracking()
                .Where(l => l.ModuleKey == module.ModuleKey)
                .OrderByDescending(l => l.Date)
                .Take(Math.Clamp(take, 1, 200))
                .Select(l => new
                {
                    id           = l.LogId,
                    date         = l.Date,
                    technicianId = l.TechnicianId,
                    technician   = l.Technician != null ? l.Technician.Name : null,
                    noteId       = l.NoteId,
                    note         = l.Note != null ? l.Note.Text : null,
                    solution     = l.Solution
                })
                .ToListAsync();

            return Ok(logs);
        }

        // (توافق قديم) GET /api/logs/{moduleId}
        [HttpGet("{moduleId}")]
        public async Task<IActionResult> GetByModule(string moduleId, [FromQuery] int take = 50)
        {
            var moduleKey = await _db.Modules.AsNoTracking()
                .Where(m => m.ModuleId == moduleId)
                .Select(m => (int?)m.ModuleKey)
                .FirstOrDefaultAsync();

            if (moduleKey is null) return Ok(Array.Empty<object>());

            var logs = await _db.Logs.AsNoTracking()
                .Where(l => l.ModuleKey == moduleKey)
                .OrderByDescending(l => l.Date)
                .Take(Math.Clamp(take, 1, 200))
                .Select(l => new
                {
                    id           = l.LogId,
                    date         = l.Date,
                    technicianId = l.TechnicianId,
                    technician   = l.Technician != null ? l.Technician.Name : null,
                    noteId       = l.NoteId,
                    note         = l.Note != null ? l.Note.Text : null,
                    solution     = l.Solution
                })
                .ToListAsync();

            return Ok(logs);
        }
    }
}
