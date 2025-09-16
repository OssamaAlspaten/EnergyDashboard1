using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EnergyDashboardBackend.Models
{
    public class Note
    {
        [Key]
        [Column("NoteId")]
        public int NoteId { get; set; }

        [Required, MaxLength(255)]
        public string Text { get; set; } = string.Empty;

        public bool IsActive { get; set; } = true;
    }
}
