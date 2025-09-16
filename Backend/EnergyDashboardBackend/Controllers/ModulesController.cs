using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnergyDashboardBackend.Data;

namespace EnergyDashboardBackend.Controllers
{
    [ApiController]
    [Route("api/modules")]
    public class ModulesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ModulesController(AppDbContext db) => _db = db;

        [HttpGet("{screenId}")]
        public async Task<IActionResult> GetByScreen(string screenId)
        {
            var rows = await _db.ModuleLatest
                .AsNoTracking()
                .Where(m => m.ScreenId == screenId)
                .OrderBy(m => m.ModuleId)
                .Select(m => new {
                    id = m.ModuleId,
                    screenId = m.ScreenId,
                    status = m.Status,
                    lastLogDate = m.LastLogDate,
                    lastTechnician = m.LastTechnician,
                    lastNote = m.LastNote
                })
                .ToListAsync();

            return Ok(rows);
        }
    }
}
