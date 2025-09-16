using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EnergyDashboardBackend.Data;

namespace EnergyDashboardBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScreensController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ScreensController(AppDbContext db) => _db = db;

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var rows = await _db.Screens
                .AsNoTracking()
                .OrderBy(s => s.Id)
                .Select(s => new {
                    id = s.Id, name = s.Name, location = s.Location
                })
                .ToListAsync();

            return Ok(rows);
        }
    }
}
