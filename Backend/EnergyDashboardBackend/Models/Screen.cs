namespace EnergyDashboardBackend.Models
{
    public class Screen
    {
        public string Id { get; set; } = default!;
        public string Name { get; set; } = default!;
        public string? Location { get; set; }
        public ICollection<Module> Modules { get; set; } = new List<Module>();
    }
}
