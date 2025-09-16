using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnergyDashboardBackend.Data;

namespace EnergyDashboardBackend.Controllers
{
    [ApiController]
    [Route("api/notes")]
    public class NotesController : ControllerBase
    {
        private readonly AppDbContext _db;
        public NotesController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await _db.Notes
                .AsNoTracking()
                .Where(n => n.IsActive)
                .OrderBy(n => n.Text)
                .Select(n => new { id = n.NoteId, title = n.Text })
                .ToListAsync();

            return Ok(list);
        }
    }
}
