using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnergyDashboardBackend.Models
{
    public class Technician
    {
        [Key]
        [Column("TechnicianId")]
        public int TechnicianId { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
