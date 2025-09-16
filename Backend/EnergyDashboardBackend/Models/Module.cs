using System.ComponentModel.DataAnnotations.Schema;

namespace EnergyDashboardBackend.Models
{
    public class Module
    {
        public int ModuleKey { get; set; }          // PK (AUTO_INCREMENT)
        public string ScreenId { get; set; } = default!;

        [Column("Id")]                               // العمود في DB اسمه Id
        public string ModuleId { get; set; } = default!; // مثل R1-M3

        public string? Status { get; set; }          // Unknown / Normal / Faulty / Risky

        public Screen? Screen { get; set; }
        public ICollection<Log> Logs { get; set; } = new List<Log>();
    }
}
