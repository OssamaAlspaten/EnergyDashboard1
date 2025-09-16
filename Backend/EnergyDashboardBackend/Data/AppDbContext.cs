using Microsoft.EntityFrameworkCore;
using EnergyDashboardBackend.Models;

namespace EnergyDashboardBackend.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}

        public DbSet<Screen> Screens => Set<Screen>();
        public DbSet<Module> Modules => Set<Module>();
        public DbSet<Log> Logs => Set<Log>();
        public DbSet<Note> Notes => Set<Note>();
        public DbSet<Technician> Technicians => Set<Technician>();
        public DbSet<ModuleLatest> ModuleLatest => Set<ModuleLatest>(); // view

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Screens
            modelBuilder.Entity<Screen>(e =>
            {
                e.ToTable("Screens");
                e.HasKey(x => x.Id);
                e.Property(x => x.Id).HasMaxLength(50);
                e.Property(x => x.Name).IsRequired().HasMaxLength(255);
                e.Property(x => x.Location).HasMaxLength(255);
            });

            // Modules
            modelBuilder.Entity<Module>(e =>
            {
                e.ToTable("Modules");
                e.HasKey(x => x.ModuleKey);
                e.Property(x => x.ScreenId).HasMaxLength(50).IsRequired();
                e.Property(x => x.ModuleId).HasColumnName("Id").HasMaxLength(50).IsRequired();
                e.Property(x => x.Status).HasMaxLength(50);
                e.HasIndex(x => new { x.ScreenId, x.ModuleId }).IsUnique();
                e.HasOne(x => x.Screen)
                    .WithMany(s => s.Modules)
                    .HasForeignKey(x => x.ScreenId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            // Technicians
            modelBuilder.Entity<Technician>(e =>
            {
                e.ToTable("Technicians");
                e.HasKey(x => x.TechnicianId);
                e.Property(x => x.Name).IsRequired().HasMaxLength(150);
                e.Property(x => x.IsActive).HasDefaultValue(true);
            });

            // Notes
            modelBuilder.Entity<Note>(e =>
            {
                e.ToTable("Notes");
                e.HasKey(x => x.NoteId);
                e.Property(x => x.Text).IsRequired().HasMaxLength(255);
                e.Property(x => x.IsActive).HasDefaultValue(true);
            });

            // Logs
            modelBuilder.Entity<Log>(e =>
            {
                e.ToTable("Logs");
                e.HasKey(x => x.LogId);
                e.Property(x => x.Solution).HasColumnType("TEXT");
                e.Property(x => x.Date).HasDefaultValueSql("CURRENT_TIMESTAMP");
                e.HasOne(x => x.Module)
                    .WithMany(m => m.Logs)
                    .HasForeignKey(x => x.ModuleKey)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Technician)
                    .WithMany()
                    .HasForeignKey(x => x.TechnicianId)
                    .OnDelete(DeleteBehavior.SetNull);
                e.HasOne(x => x.Note)
                    .WithMany()
                    .HasForeignKey(x => x.NoteId)
                    .OnDelete(DeleteBehavior.SetNull);
                e.HasIndex(x => x.ModuleKey);
            });

            // View v_module_latest
            modelBuilder.Entity<ModuleLatest>(e =>
            {
                e.ToView("v_module_latest");
                e.HasNoKey();
            });
        }
    }
}
