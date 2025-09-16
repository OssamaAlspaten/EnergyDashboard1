namespace EnergyDashboardBackend.Models
{
    public class ModuleLatest
    {
        public int ModuleKey { get; set; }
        public string ScreenId { get; set; } = default!;
        public string ModuleId { get; set; } = default!;
        public string? Status { get; set; }
        public DateTime? LastLogDate { get; set; }
        public string? LastTechnician { get; set; }
        public string? LastNote { get; set; }
    }
}
