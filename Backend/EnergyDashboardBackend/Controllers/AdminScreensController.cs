using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnergyDashboardBackend.Data;
using EnergyDashboardBackend.Models;
using System.ComponentModel.DataAnnotations;

namespace EnergyDashboardBackend.Controllers
{
    [ApiController]
    [Route("api/admin/screens")]
    [Authorize]
    public class AdminScreensController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdminScreensController(AppDbContext db) => _db = db;

        private const int ROWS = 12;
        private const int COLS = 8;

        public class AddScreenDto
        {
            [Required, MaxLength(50)]  public string Id { get; set; } = default!;
            [Required, MaxLength(255)] public string Name { get; set; } = default!;
            [MaxLength(255)]           public string? Location { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddScreenDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            await using var tx = await _db.Database.BeginTransactionAsync();

            if (await _db.Screens.AnyAsync(s => s.Id == dto.Id))
                return Conflict(new { message = "Screen already exists" });

            // 1) إضافة الشاشة
            var s = new Screen { Id = dto.Id, Name = dto.Name, Location = dto.Location };
            _db.Screens.Add(s);
            await _db.SaveChangesAsync();

            // 2) زرع 12×8 Modules في الداتابيس
            var toAdd = new List<Module>(ROWS * COLS);
            for (int r = 1; r <= ROWS; r++)
                for (int c = 1; c <= COLS; c++)
                    toAdd.Add(new Module { ScreenId = dto.Id, ModuleId = $"R{r}-M{c}", Status = "Unknown" });

            _db.Modules.AddRange(toAdd);
            await _db.SaveChangesAsync();

            await tx.CommitAsync();

            return Ok(new { ok = true, screen = new { s.Id, s.Name, s.Location }, modulesAdded = toAdd.Count });
        }

        // تأكيد/إكمال الموديولات (Idempotent)
        [HttpPost("{id}/ensure-modules")]
        public async Task<IActionResult> EnsureModules(string id)
        {
            var exists = await _db.Screens.AnyAsync(s => s.Id == id);
            if (!exists) return NotFound(new { message = "Screen not found" });

            var existingIds = await _db.Modules
                .Where(m => m.ScreenId == id)
                .Select(m => m.ModuleId)
                .ToListAsync();
            var exist = new HashSet<string>(existingIds, StringComparer.Ordinal);

            var need = new List<Module>();
            for (int r = 1; r <= ROWS; r++)
                for (int c = 1; c <= COLS; c++)
                {
                    var mid = $"R{r}-M{c}";
                    if (!exist.Contains(mid))
                        need.Add(new Module { ScreenId = id, ModuleId = mid, Status = "Unknown" });
                }

            if (need.Count > 0)
            {
                _db.Modules.AddRange(need);
                await _db.SaveChangesAsync();
            }

            return Ok(new { ok = true, added = need.Count });
        }

        // حذف الشاشة + كل ما يتعلق بها (Logs ثم Modules ثم Screen)
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            await using var tx = await _db.Database.BeginTransactionAsync();

            // ملاحظة: لا نستخدم FindAsync لأن PK ليس Id النصّي
            var screen = await _db.Screens.FirstOrDefaultAsync(s => s.Id == id);
            if (screen is null) return NotFound(new { message = "Screen not found" });

            // اجلب مفاتيح الموديولات لهذه الشاشة
            var moduleKeys = await _db.Modules
                .Where(m => m.ScreenId == id)
                .Select(m => m.ModuleKey)
                .ToListAsync();

            // 1) احذف السجلات المرتبطة (إن وُجدت علاقة بـ ModuleKey)
            if (moduleKeys.Count > 0)
            {
                var logs = _db.Logs.Where(l => moduleKeys.Contains(l.ModuleKey));
                _db.Logs.RemoveRange(logs);
            }

            // 2) احذف الموديولات
            _db.Modules.RemoveRange(_db.Modules.Where(m => m.ScreenId == id));

            // 3) احذف الشاشة
            _db.Screens.Remove(screen);

            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return Ok(new { ok = true, removedModules = moduleKeys.Count });
        }

        // (اختياري) إعادة توليد الموديولات لهذه الشاشة من الصفر
        [HttpPost("{id}/regenerate")]
        public async Task<IActionResult> Regenerate(string id)
        {
            var screen = await _db.Screens.FirstOrDefaultAsync(s => s.Id == id);
            if (screen is null) return NotFound(new { message = "Screen not found" });

            await using var tx = await _db.Database.BeginTransactionAsync();

            var oldKeys = await _db.Modules
                .Where(m => m.ScreenId == id)
                .Select(m => m.ModuleKey)
                .ToListAsync();

            if (oldKeys.Count > 0)
            {
                _db.Logs.RemoveRange(_db.Logs.Where(l => oldKeys.Contains(l.ModuleKey)));
                _db.Modules.RemoveRange(_db.Modules.Where(m => m.ScreenId == id));
            }

            var toAdd = new List<Module>(ROWS * COLS);
            for (int r = 1; r <= ROWS; r++)
                for (int c = 1; c <= COLS; c++)
                    toAdd.Add(new Module { ScreenId = id, ModuleId = $"R{r}-M{c}", Status = "Unknown" });

            _db.Modules.AddRange(toAdd);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            return Ok(new { ok = true, added = toAdd.Count });
        }
    }
}
