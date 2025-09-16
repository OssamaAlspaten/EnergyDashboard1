using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnergyDashboardBackend.Data;

namespace EnergyDashboardBackend.Controllers
{
    [ApiController]
    [Route("api/technicians")]
    public class TechniciansController : ControllerBase
    {
        private readonly AppDbContext _db;
        public TechniciansController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var list = await _db.Technicians
                .AsNoTracking()
                .Where(t => t.IsActive)
                .OrderBy(t => t.Name)
                .Select(t => new { id = t.TechnicianId, name = t.Name })
                .ToListAsync();

            return Ok(list);
        }
    }
}
