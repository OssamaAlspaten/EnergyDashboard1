using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnergyDashboardBackend.Data;

namespace EnergyDashboardBackend.Controllers
{
    [ApiController]
    [Route("api/admin/modules")]
    [Authorize] // يتطلب JWT
    public class AdminModulesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public AdminModulesController(AppDbContext db) => _db = db;

        // GET /api/admin/modules/{screenId}
        // يعرض جميع الموديولات من جدول Modules حتى لو ما عليها أي لوج
        [HttpGet("{screenId}")]
        public async Task<IActionResult> GetByScreen(string screenId)
        {
            var rows = await _db.Modules
                .AsNoTracking()
                .Where(m => m.ScreenId == screenId)
                .OrderBy(m => m.ModuleId)
                .Select(m => new { id = m.ModuleId, status = m.Status })
                .ToListAsync();

            return Ok(rows);
        }
    }
}
