namespace EnergyDashboardBackend.Models
{
    public class Log
    {
        public int LogId { get; set; }
        public int ModuleKey { get; set; }
        public DateTime Date { get; set; }
        public int? TechnicianId { get; set; }
        public int? NoteId { get; set; }
        public string? Solution { get; set; }

        public Module? Module { get; set; }
        public Technician? Technician { get; set; }
        public Note? Note { get; set; }
    }
}
